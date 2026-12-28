# Continuous Integration

We use [Appveyor](https://www.appveyor.com/) for CI.
When a commit is pushed to the GitHub repository, AppVeyor clones the repo and builds and tests it using the Cake build script.
If it is a tag build, the release is deployed to GitHub Releases as a draft and to Chocolatey.

### Windows ARM64

AppVeyor doesn't have Windows ARM64 machines, so native ARM64 builds use [GitHub Actions](../.github/workflows/windows-arm64.yml) with the same Cake script.
Debug and Release are built, tested and packaged. On tag builds, `Captura-Portable-ARM64.zip` and `Captura-Setup-ARM64.exe` are added to the same GitHub Release.
The Chocolatey package is only published from AppVeyor.

To embed the API keys, add `imgur_client_id`, `yt_client_id` and `yt_client_secret` as repository secrets.

ARM64 dev builds are in the **Artifacts** section of each workflow run.

### Getting dev builds

> Dev builds can be unstable and should be used for testing purposes only.

1. Go to [AppVeyor project](https://ci.appveyor.com/project/MathewSachin/Captura/branch/master) page.

2. Select Build Configuration: **Debug** or **Release**.

   ![img](https://mathewsachin.github.io/Captura/assets/dev-builds/1.png)

3. Open **Artifacts** tab.

   ![img](https://mathewsachin.github.io/Captura/assets/dev-builds/2.png)

4. Download the Portable or Setup version according to your need.

   ![img](https://mathewsachin.github.io/Captura/assets/dev-builds/3.png)