# 图书管理系统

一个作品级全栈图书管理系统，包含 .NET 8 API、Vue 3 PC 管理后台、Vue 3 移动 H5 和 Docker Compose 部署配置。

## 功能范围

- 管理员登录：`admin / admin123`
- 移动端读者登录：`reader / reader123`
- 图书入库、库存副本、分类、读者登记
- 借书、还书、续借、逾期查询
- 预约提交、取消、完成处理
- 仪表盘统计：藏书、可借、在借、逾期、热门图书、30 天趋势

## 本地开发

后端：

```powershell
dotnet test LibraryManagement.sln
dotnet run --project src/Library.Api
```

如果本机没有 PostgreSQL，可以用 SQLite 开发模式直接启动：

```powershell
$env:Database__Provider="Sqlite"
$env:ConnectionStrings__DefaultConnection="Data Source=library-dev.db"
dotnet run --project src/Library.Api
```

PC 管理台：

```powershell
npm install
npm run dev:admin
```

移动 H5：

```powershell
npm run dev:mobile
```

本地 Vite 开发地址分别是：

- 管理台：`http://localhost:5173/admin/`
- 移动端：`http://localhost:5174/m/`
- API：`http://localhost:5137/api/health`

## 验证

```powershell
dotnet test LibraryManagement.sln
npm run typecheck
npm run test
npm run build
```

## Docker 部署

```powershell
docker compose up --build
```

启动后访问：

- 管理台：`http://localhost:8080/admin/`
- 移动端：`http://localhost:8080/m/`
- 健康检查：`http://localhost:8080/api/health`

上线到云服务器时，把 `docker-compose.yml` 里的数据库密码和 `Jwt__Key` 换成生产值，再开放服务器 8080 端口或接入域名反向代理。

## Render 一体化部署

仓库根目录已经提供 `render.yaml`。推送到 GitHub 后，在 Render 里选择 Blueprint 部署这个仓库，会创建：

- `library-management`：一个 Docker Web Service，同时托管 API、PC 后台和移动 H5。
- `library-management-db`：一个 Render PostgreSQL 数据库。

部署完成后访问 Render 分配的域名：

- 管理台：`https://你的服务名.onrender.com/admin/`
- 移动端：`https://你的服务名.onrender.com/m/`
- 健康检查：`https://你的服务名.onrender.com/api/health`

Render 免费 Web Service 可能会休眠，首次访问会慢。免费 PostgreSQL 适合演示，不适合长期保存生产数据。

## GitHub Codespaces 临时外网预览

如果只想最快拿到一个外网可访问地址，不想折腾服务器或 Render，可以用 Codespaces：

1. 打开 GitHub 仓库。
2. 点击 `Code` -> `Codespaces` -> `Create codespace on develop`。
3. 等环境创建完成。
4. 在 Codespaces 终端运行：

```bash
bash scripts/start-codespaces.sh
```

启动后打开转发的 5137 端口，访问：

- `/admin/`
- `/m/`
- `/api/health`

这是开发预览方案，适合临时给别人看；Codespaces 停止后地址会失效。
