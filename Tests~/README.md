# Disposable editor checks

Use a new project with graphics enabled. Copy IconProbe.cs to Assets/Editor. Install only VRCIcons and run Unity with `-batchmode -quit -executeMethod IconProbe.Run`. All 50 properties should return null. Import the sample to verify Editor API compilation.

To check integration, install HierarchyDecorator, VRCIcons, VRChat Avatars SDK and Modular Avatar. Copy SdkIconProbe.cs into Assets/Editor and create an empty ProjectSettings/SdkIconProbe.enabled. Run `-batchmode -executeMethod HierarchyDecoratorCI.SdkIconProbe.Run` in that disposable project. See Logs/sdk-icons.txt for the 31 avatar checks. All 31 components must resolve to a texture. The probe checks all 19 MA badges, both preview themes for the six theme-dependent MA components, and the six VRC constraint icons against Unity artwork with teal pins. Install AAO in the avatar fixture to check all 17 additional properties and their HierarchyDecorator lookups.

For the scene descriptor and mirror, use a separate disposable project with the Worlds SDK, both icon packages and the same probe. Also create ProjectSettings/WorldIconProbe.enabled. Run the same method and check both Worlds entries and the shared Pipeline Manager.
