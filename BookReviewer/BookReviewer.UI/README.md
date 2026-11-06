# BookReviewer.UI (.NET 10 · ASP.NET Core MVC)

Navegador → **BookReviewer.UI** → BookReviewer.API → MySQL

## Como rodar
1. Rode primeiro a BookReviewer.API (http://localhost:5058).
2. Nesta pasta: `dotnet run` → http://localhost:5100

## Contas de teste (criadas pela API)
| Perfil | E-mail | Senha |
|---|---|---|
| Administrador | admin@bookreviewer.com | Admin@123 |
| Cliente | leitor@bookreviewer.com | Leitor@123 |

## Páginas
- **Públicas/usuário:** Home, Livros, Detalhes do livro, reviews (criar/editar/excluir), Favoritos, Meu Perfil, Minhas Reviews, Login/Cadastro, Tendências.
- **Administração** (`/Admin`, apenas perfil Administrador; link "Administração" no menu do usuário):
  Dashboard, Livros (listar/cadastrar/editar/visualizar/excluir com capa), Reviews (moderação com filtro por livro),
  Usuários (listar/visualizar/desativar), Banners (CRUD + ativar/desativar + upload), Autores em Destaque
  (CRUD + ativar/desativar + upload) e Destaque do Mês (escolha manual).

A URL da API fica só em `ApiSettings:BaseUrl` (appsettings.json).
