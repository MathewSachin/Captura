readonly var sourceFolder = Directory("src");
readonly var tempFolder = Directory("temp");
readonly var distFolder = Directory("dist");
readonly var licensesFolder = Directory("licenses");
readonly var chocoFolder = Directory("choco");

readonly var slnPath = sourceFolder + File("Captura.sln");

// AnyCPU or ARM64
readonly var platform = Argument("platform", "AnyCPU");
readonly var isArm64 = platform == "ARM64";
readonly var artifactSuffix = isArm64 ? "-ARM64" : "";

readonly var PortablePath = tempFolder + File($"Captura-Portable{artifactSuffix}.zip");
readonly var SetupPath = tempFolder + File($"Captura-Setup{artifactSuffix}.exe");

const string Release = "Release";