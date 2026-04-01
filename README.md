# ImpostorAnyVersion

Among Us の Impostor サーバーに、特定のゲームバージョンを追加して接続を許可するためのプラグインです。

## 機能

- `ICompatibilityManager` を使用して、サーバーが認識していないゲームバージョンを追加で登録します。
- デフォルトでは 2020 年から 2030 年のいくつかのバージョンを登録するサンプルコードが含まれています。

## インストール

1. [Releases](https://github.com/YourName/ImpostorAnyVersion/releases) から `ImpostorAnyVersion.dll` をダウンロードします。
2. Impostor サーバーの `plugins` フォルダに配置します。
3. サーバーを起動します。

## 開発

### 必要条件

- .NET 8.0 SDK

### ビルド

```bash
dotnet build --configuration Release
```

## GitHub Actions

このリポジトリには、プッシュ時に自動的にビルドを行い、タグが打たれた際にリリースを作成するワークフローが含まれています。

1. `main` または `master` ブランチへのプッシュでビルド確認。
2. `v*` (例: `v1.0.0`) のタグをプッシュすると自動的に GitHub Release が作成され、DLL がアップロードされます。
