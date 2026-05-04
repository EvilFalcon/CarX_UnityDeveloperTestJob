using System;

namespace Config
{
	public sealed class SerializedTowerDefenseConfigProvider : ITowerDefenseConfigProvider
	{
		public TowerDefenseConfig Config { get; }

		public SerializedTowerDefenseConfigProvider(TowerDefenseConfig config)
		{
			Config = config != null ? config : throw new ArgumentNullException(nameof(config));
		}
	}
}
