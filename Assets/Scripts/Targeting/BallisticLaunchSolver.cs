using UnityEngine;

namespace Targeting
{
    public static class BallisticLaunchSolver
    {
        public static bool TrySolve(Vector3 origin, Vector3 target, float downAcceleration, float straightLineNominalSpeed,
            out Vector3 launchVelocity, out float flightTime, bool preferMortarHighArc = false)
        {
            launchVelocity = default;
            flightTime = 0f;

            var displacement = target - origin;
            
            if (displacement.sqrMagnitude < 1e-8f)
                return false;

            var nominalSpeed = Mathf.Max(0.01f, straightLineNominalSpeed);

            if (downAcceleration <= 0f)
            {
                var straightLineDistance = displacement.magnitude;
                flightTime = straightLineDistance / nominalSpeed;
                launchVelocity = displacement / flightTime;

                return true;
            }

            if (preferMortarHighArc && TrySolveMortarHighArc(displacement, downAcceleration, nominalSpeed, out launchVelocity, out flightTime))
                return true;

            return TrySolveWithGravity(displacement, downAcceleration, out launchVelocity, out flightTime);
        }

        private static bool TrySolveWithGravity(Vector3 delta, float downAcceleration, out Vector3 launchVelocity, out float flightTime)
        {
            var horizontalDistanceXZ = Mathf.Sqrt(delta.x * delta.x + delta.z * delta.z);
            var timeLowerBound = 0.05f;
            var timeUpperBound = Mathf.Clamp(
                Mathf.Max(horizontalDistanceXZ * 0.5f + Mathf.Abs(delta.y) * 0.35f, 2f * Mathf.Sqrt(delta.magnitude / Mathf.Max(0.01f, downAcceleration))),
                0.15f, 25f);

            var bestSpeedSquared = float.MaxValue;
            launchVelocity = Vector3.zero;
            flightTime = 1f;

            const int samples = 128;

            for (var sampleIndex = 0; sampleIndex <= samples; sampleIndex++)
            {
                var candidateFlightTime = Mathf.Lerp(timeLowerBound, timeUpperBound, sampleIndex / (float)samples);
                var candidateVelocity = VelocityForFlightTime(delta, downAcceleration, candidateFlightTime);
                var speedSquared = candidateVelocity.sqrMagnitude;

                if (speedSquared >= bestSpeedSquared)
                    continue;

                bestSpeedSquared = speedSquared;
                launchVelocity = candidateVelocity;
                flightTime = candidateFlightTime;
            }

            RefineMinSpeed(delta, downAcceleration, ref launchVelocity, ref flightTime, ref bestSpeedSquared, timeLowerBound, timeUpperBound);
            return launchVelocity.sqrMagnitude > 1e-8f;
        }

        private static bool TrySolveMortarHighArc(Vector3 delta, float downAcceleration, float maxSpeed, out Vector3 launchVelocity, out float flightTime)
        {
            launchVelocity = default;
            flightTime = 0f;

            var horizontalDistanceXZ = Mathf.Sqrt(delta.x * delta.x + delta.z * delta.z);
            var timeLowerBound = 0.05f;
            var timeUpperBound =
                Mathf.Clamp(
                    Mathf.Max(horizontalDistanceXZ * 0.5f + Mathf.Abs(delta.y) * 0.35f, 2f * Mathf.Sqrt(delta.magnitude / Mathf.Max(0.01f, downAcceleration))),
                    0.15f, 25f);

            var maxSpeedSquared = maxSpeed * maxSpeed;
            var bestFlightTime = -1f;
            var bestVelocity = Vector3.zero;

            const int samples = 256;

            for (var sampleIndex = 0; sampleIndex <= samples; sampleIndex++)
            {
                var candidateFlightTime = Mathf.Lerp(timeLowerBound, timeUpperBound, sampleIndex / (float)samples);
                var candidateVelocity = VelocityForFlightTime(delta, downAcceleration, candidateFlightTime);

                if (candidateVelocity.sqrMagnitude > maxSpeedSquared)
                    continue;

                if (!(candidateFlightTime > bestFlightTime))
                    continue;

                bestFlightTime = candidateFlightTime;
                bestVelocity = candidateVelocity;
            }

            if (!(bestFlightTime > 0f))
                return TrySolveWithGravity(delta, downAcceleration, out launchVelocity, out flightTime);

            RefineMortarMaxTime(delta, downAcceleration, maxSpeedSquared, ref bestVelocity, ref bestFlightTime, timeLowerBound, timeUpperBound);
            launchVelocity = bestVelocity;
            flightTime = bestFlightTime;

            return launchVelocity.sqrMagnitude > 1e-8f;
        }

        private static void RefineMortarMaxTime(Vector3 delta, float downAcceleration, float maxSpeedSquared, ref Vector3 bestVelocity,
            ref float bestFlightTime, float timeLowerBound, float timeUpperBound)
        {
            for (var refinementPass = 0; refinementPass < 6; refinementPass++)
            {
                var searchSpan = (timeUpperBound - timeLowerBound) * 0.2f;
                var refineWindowStart = Mathf.Max(timeLowerBound, bestFlightTime - searchSpan);
                var refineWindowEnd = Mathf.Min(timeUpperBound, bestFlightTime + searchSpan);
                if (refineWindowEnd - refineWindowStart < 1e-4f) break;

                for (var sampleIndex = 0; sampleIndex <= 48; sampleIndex++)
                {
                    var candidateFlightTime = Mathf.Lerp(refineWindowStart, refineWindowEnd, sampleIndex / 48f);
                    var candidateVelocity = VelocityForFlightTime(delta, downAcceleration, candidateFlightTime);

                    if (candidateVelocity.sqrMagnitude > maxSpeedSquared)
                        continue;

                    if (!(candidateFlightTime > bestFlightTime))
                        continue;

                    bestFlightTime = candidateFlightTime;
                    bestVelocity = candidateVelocity;
                }
            }
        }

        private static Vector3 VelocityForFlightTime(Vector3 delta, float downAcceleration, float flightTime)
        {
            var inverseFlightTime = 1f / flightTime;
            return new Vector3(delta.x * inverseFlightTime, delta.y * inverseFlightTime + 0.5f * downAcceleration * flightTime, delta.z * inverseFlightTime);
        }

        private static void RefineMinSpeed(Vector3 delta, float downAcceleration, ref Vector3 bestVelocity, ref float bestFlightTime,
            ref float bestSpeedSquared,
            float timeLowerBound, float timeUpperBound)
        {
            for (var refinementPass = 0; refinementPass < 6; refinementPass++)
            {
                var searchSpan = (timeUpperBound - timeLowerBound) * 0.2f;
                var refineWindowStart = Mathf.Max(timeLowerBound, bestFlightTime - searchSpan);
                var refineWindowEnd = Mathf.Min(timeUpperBound, bestFlightTime + searchSpan);
                if (refineWindowEnd - refineWindowStart < 1e-4f) break;

                for (var sampleIndex = 0; sampleIndex <= 48; sampleIndex++)
                {
                    var candidateFlightTime = Mathf.Lerp(refineWindowStart, refineWindowEnd, sampleIndex / 48f);
                    var candidateVelocity = VelocityForFlightTime(delta, downAcceleration, candidateFlightTime);
                    var speedSquared = candidateVelocity.sqrMagnitude;

                    if (speedSquared >= bestSpeedSquared)
                        continue;

                    bestSpeedSquared = speedSquared;
                    bestVelocity = candidateVelocity;
                    bestFlightTime = candidateFlightTime;
                }
            }
        }
    }
}