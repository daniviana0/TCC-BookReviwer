# BookReviewer.API (.NET 10 · ASP.NET Core Web API)

BookReviewer.UI → HTTP → **BookReviewer.API** → MySQL/MariaDB (XAMPP)

## Como rodar (sem comandos extras)
1. No painel do XAMPP, clique em **Start** no **MySQL**.
2. Na pasta do projeto: `dotnet run`
3. O Swagger abre em http://localhost:5058/swagger

Na primeira execução a API cria sozinha o banco `bookreviewer`, todas as tabelas, os perfis
**Administrador** e **Cliente**, as contas de teste e 5 livros de exemplo.
Não é preciso instalar o `dotnet-ef` nem criar migrations.

Se o usuário `root` do seu MySQL tiver senha, preencha `pwd=` em `ConnectionStrings:Conexao` no `appsettings.json`.

## Contas de teste
| Perfil | E-mail | Senha |
|---|---|---|
| Administrador | admin@bookreviewer.com | Admin@123 |
| Cliente | leitor@bookreviewer.com | Leitor@123 |

Os dados ficam na seção `SeedUsers` do `appsettings.json`.

## Recriar o banco do zero
Se você alterar Models/AppDbContext ou quiser limpar os dados: no phpMyAdmin, exclua o banco
`bookreviewer` e rode `dotnet run` de novo.

## Pacotes
- O Pomelo.EntityFrameworkCore.MySql ainda não tem versão para EF Core 10 (a mais recente, 9.0.0, exige EF Core 9.0.x).
  Por isso Pomelo, Identity.EntityFrameworkCore e EntityFrameworkCore.Design ficam na linha 9.x; todos rodam em net10.0.
- JWT Bearer e Swagger usam as versões do .NET 10.
- `Microsoft.OpenApi` 2.7.5 e `MySqlConnector` 2.6.2 são referenciados diretamente para eliminar os avisos de
  vulnerabilidade NU1902/NU1903 das versões que vinham junto com o Swagger e o Pomelo.

## Convenções
- Rotas: `api/{recurso}` em inglês, kebab-case (`books`, `reviews`, `favorites`, `featured-authors`).
- JSON camelCase; propriedades em português, iguais aos DTOs da UI (`titulo`, `mediaAvaliacoes`, `capaUrl`...).
- Imagens em `wwwroot/img/{livros|banners|autores|usuarios}` com nome GUID; a API devolve **URL absoluta**.
- Datas em UTC. Autor de review/favorito = sempre o usuário do token.

## Formato de erro (todos os endpoints)
```json
{ "statusCode": 400, "message": "Um ou mais campos são inválidos.", "errors": { "Comentario": ["..."] } }
```
400 validação · 401 não autenticado · 403 sem permissão · 404 não encontrado · 409 conflito · 500 erro interno (`details` só em Development).

## Endpoints
| Método | Rota | Acesso | Corpo → Resposta |
|---|---|---|---|
| POST | /api/auth/register | público | `{nome,email,senha}` → 201 AuthResponseDto |
| POST | /api/auth/login | público | `{email,senha}` → 200 `{token,expiration,user}` |
| GET | /api/auth/me | autenticado | → UserDto |
| GET | /api/auth/validate | autenticado | → `{valido,user}` |
| GET | /api/users/me | autenticado | → ProfileDto |
| GET | /api/users · /api/users/{id} | admin | → UserAdminDto[] · UserAdminDto |
| PATCH | /api/users/{id}/deactivate | admin | → 204 |
| GET | /api/home | público* | → HomeDto |
| GET | /api/books?search=&genre= | público* | → BookDto[] |
| GET | /api/books/genres | público | → string[] |
| GET | /api/books/{id} | público* | → BookDto |
| POST · PUT · DELETE | /api/books · /api/books/{id} | admin | multipart `Titulo,Autor,Genero,Sinopse,Capa?,RemoverCapa?` |
| GET | /api/books/{id}/reviews | público | → ReviewDto[] |
| POST | /api/books/{id}/reviews | autenticado | `{nota,comentario}` → 201 · 409 se já avaliou |
| GET | /api/reviews?livroId=&usuarioId= | admin | → ReviewDto[] |
| GET | /api/reviews/me | autenticado | → ReviewDto[] |
| GET | /api/reviews/{id} | público | → ReviewDto |
| PUT | /api/reviews/{id} | autor | `{nota,comentario}` → ReviewDto |
| DELETE | /api/reviews/{id} | autor ou admin | → 204 |
| GET | /api/favorites | autenticado | → BookDto[] |
| GET · POST · DELETE | /api/favorites/{bookId} | autenticado | status · 201 (409 se duplicado) · 204 |
| GET | /api/banners | público | → BannerDto[] (ativos) |
| GET · POST · PUT · DELETE · PATCH | /api/banners/all · /{id} · /{id}/toggle | admin | multipart `Titulo,Descricao?,Link?,Ativo,Imagem` |
| GET | /api/featured-authors | público | → FeaturedAuthorDto[] (ativos) |
| GET · POST · PUT · DELETE · PATCH | /api/featured-authors/all · /{id} · /{id}/toggle | admin | multipart `Nome,Descricao?,Ativo,Imagem?` |
| GET | /api/featured-book | público* | → `{mes,ano,dataDefinicao,livro}` · 404 se não definido |
| PUT | /api/featured-book | admin | `{livroId,mes?,ano?}` |
| GET | /api/admin/dashboard | admin | → DashboardDto |

\* se o token for enviado, `isFavorito` vem preenchido.

## Roteiro de teste no Swagger
1. `POST /api/auth/login` com o admin → copie `token` → **Authorize** → cole o token.
2. `POST /api/books/1/reviews` com `{ "nota": 5, "comentario": "" }` → **400**.
3. Mesmo endpoint com comentário de 10+ caracteres → **201**; repetir → **409**.
4. `GET /api/books/1` → `totalReviews = 1`, `mediaAvaliacoes = 5`.
5. Login com o leitor → Authorize → `PUT /api/reviews/{id da review do admin}` → **403**; `GET /api/users` → **403**.
6. `POST /api/favorites/1` duas vezes → 201 e depois **409**.
7. Como admin: `PUT /api/featured-book` `{ "livroId": 2 }` → `GET /api/home` mostra `destaqueDoMes`.
