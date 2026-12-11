// 接続したいサーバーの行だけコメント（//）を外して使います。
// このファイル自体はテンプレートです。Param.csx へコピーして編集してください（Param.csx は Git 管理外）。

// 1. ローカルの Paper + McRemote サーバー（既定）
string Host = "127.0.0.1";
int Port = 25575;

// 2. ローカルの .NET 箱庭サーバー
// string Host = "127.0.0.1";
// int Port = 25585;

// 3. 公式マイクラ箱庭サーバー（protocol 24.0.0）
// string Host = "sb.mc-remote.com";
// int Port = 25575;

// 4. 公式 .NET 箱庭サーバー（protocol 24.0.0）
// string Host = "dotnet-sb.mc-remote.com";
// int Port = 25586;

// 建築原点・次元（null のままならサーバー既定の原点を使います）
string Dimension = "minecraft:overworld";
int? OriginX = null;
int? OriginY = null;
int? OriginZ = null;
// 例: 手動で指定する場合
// int? OriginX = 200;
// int? OriginY = 0;
// int? OriginZ = 200;
