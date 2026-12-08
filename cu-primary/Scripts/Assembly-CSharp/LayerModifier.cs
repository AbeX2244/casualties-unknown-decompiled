public abstract class LayerModifier
{
	public static LayerModifier[] availableModifiers = new LayerModifier[11]
	{
		new FoggyModifier(0),
		new WarmModifier(1),
		new HotModifier(2),
		new ColdModifier(3),
		new FreezingModifier(4),
		new FloodedModifier(5),
		new DryModifier(6),
		new RainyModifier(7)
		{
			hideOnFirstLayer = true
		},
		new InfestedModifier(8),
		new IonizedModifier(9)
		{
			hideOnFirstLayer = true
		},
		new UnchippedModifier(10)
		{
			hideOnFirstLayer = true
		}
	};

	public bool active;

	public int modifierIndex;

	public bool hideOnFirstLayer;

	public abstract void Initialize(WorldGeneration world);

	public abstract void Disable(WorldGeneration world);

	public LayerModifier(int index)
	{
		modifierIndex = index;
	}
}
