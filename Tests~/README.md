# Disposable editor checks

Use a new project with graphics enabled. Copy IconProbe.cs to Assets/Editor. Install only VRCIcons and run Unity with `-batchmode -quit -executeMethod IconProbe.Run`. All 61 properties should return null. Import the sample to verify Editor API compilation.

To check integration, install EditorIcons, HierarchyDecorator, VRCIcons, VRChat Avatars SDK and Modular Avatar. Copy SdkIconProbe.cs into Assets/Editor and create an empty ProjectSettings/SdkIconProbe.enabled. Run `-batchmode -executeMethod HierarchyDecoratorCI.SdkIconProbe.Run` in that disposable project. See Logs/sdk-icons.txt for the 37 avatar checks. All 37 components must resolve to a texture. The probe checks all 25 MA badges, both preview themes for the seven theme-dependent MA components, and the six VRC constraint icons against Unity artwork with teal pins. Install AAO in the avatar fixture to check all 17 additional properties and their HierarchyDecorator lookups.

For the scene descriptor and mirror, use a separate disposable project with the Worlds SDK, EditorIcons, VRCIcons, HierarchyDecorator and the same probe. Also create ProjectSettings/WorldIconProbe.enabled. Run the same method and check the scene descriptor, mirror, shared Pipeline Manager and both Udon rules.

For source transitions, copy the contents of Rules into Assets in a disposable project with EditorIcons, VRCIcons, HierarchyDecorator and InspectorDecorator. Run `-batchmode -quit -executeMethod RuleProbe.Run`. The probe assigns temporary icons to its own script, tests two providers, and restores the original assignment.
