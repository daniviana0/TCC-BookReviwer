-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 18/11/2026 às 18:48
-- Versão do servidor: 10.4.32-MariaDB
-- Versão do PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `bookreviewer`
--

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetroleclaims`
--

CREATE TABLE `aspnetroleclaims` (
  `Id` int(11) NOT NULL,
  `RoleId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetroles`
--

CREATE TABLE `aspnetroles` (
  `Id` varchar(255) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `aspnetroles`
--

INSERT INTO `aspnetroles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`) VALUES
('5d7965c0-e853-49dd-a6f2-545015058142', 'Cliente', 'CLIENTE', '91631075-aaa8-4d06-97e4-ea44bddbb33e'),
('d2935101-982b-490f-a3de-0d8613f24af5', 'Administrador', 'ADMINISTRADOR', '23b2a1eb-970e-4812-8e6d-04517747f71a');

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetuserclaims`
--

CREATE TABLE `aspnetuserclaims` (
  `Id` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetuserlogins`
--

CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) NOT NULL,
  `ProviderKey` varchar(255) NOT NULL,
  `ProviderDisplayName` longtext DEFAULT NULL,
  `UserId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetuserroles`
--

CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) NOT NULL,
  `RoleId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `aspnetuserroles`
--

INSERT INTO `aspnetuserroles` (`UserId`, `RoleId`) VALUES
('0cc94baa-c916-4f05-9680-8fb17ce363ec', 'd2935101-982b-490f-a3de-0d8613f24af5'),
('0e8e1ca1-61f0-4170-b8f2-35295c667c1e', '5d7965c0-e853-49dd-a6f2-545015058142'),
('0fe93d38-fe35-44eb-8178-71cdffc22a52', '5d7965c0-e853-49dd-a6f2-545015058142'),
('40c3d855-6673-4337-8e6c-93c204c3dc5b', '5d7965c0-e853-49dd-a6f2-545015058142'),
('8fd4f688-49cb-4d4e-94de-4c1522047764', '5d7965c0-e853-49dd-a6f2-545015058142');

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetusers`
--

CREATE TABLE `aspnetusers` (
  `Id` varchar(255) NOT NULL,
  `Nome` varchar(60) NOT NULL,
  `Ativo` tinyint(1) NOT NULL,
  `DataCadastro` datetime(6) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext DEFAULT NULL,
  `SecurityStamp` longtext DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  `PhoneNumber` longtext DEFAULT NULL,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `aspnetusers`
--

INSERT INTO `aspnetusers` (`Id`, `Nome`, `Ativo`, `DataCadastro`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`) VALUES
('0cc94baa-c916-4f05-9680-8fb17ce363ec', 'Administrador', 1, '2026-11-06 11:10:58.777514', 'admin@bookreviewer.com', 'ADMIN@BOOKREVIEWER.COM', 'admin@bookreviewer.com', 'ADMIN@BOOKREVIEWER.COM', 1, 'AQAAAAIAAYagAAAAEA/anEDRyOJPXezjbKt2592Hk18MQqabOQztXPpUbyXkWqynFcTPrjbCu1upkj/Qrg==', 'KPXJBEC2IOTTSEW7GJWCYB7UK2KEK2ZH', '1708d513-c3e4-433b-b9a6-02b3bb1a96f0', NULL, 0, 0, NULL, 1, 0),
('0e8e1ca1-61f0-4170-b8f2-35295c667c1e', 'Daniel Viana', 1, '2026-11-18 17:45:48.064536', 'danivianadecarvalho@gmail.com', 'DANIVIANADECARVALHO@GMAIL.COM', 'danivianadecarvalho@gmail.com', 'DANIVIANADECARVALHO@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAELPHuMSE7bDFBCBBovxhlPdZRF7FrfURI9+O8BS0QTwdIQ/HMau/kcuyq/0cvHA+DQ==', 'ABEUFBFO3G3YNAGTDDMG7YOQXILWZM7T', 'e7b2da81-9465-4f5c-84d1-7d9033a64739', NULL, 0, 0, NULL, 1, 0),
('0fe93d38-fe35-44eb-8178-71cdffc22a52', 'Leitor Teste', 1, '2026-11-06 11:10:58.959466', 'leitor@bookreviewer.com', 'LEITOR@BOOKREVIEWER.COM', 'leitor@bookreviewer.com', 'LEITOR@BOOKREVIEWER.COM', 1, 'AQAAAAIAAYagAAAAEMff3ZYOIOlCh3Rl6ahApzwo1jpXoI5jOWhM06Cu4lhIZS72a7Ry5azJfHGvBtQ3Pg==', 'TFZMHD5J2LUFGLAY3QQWLYOJEEVZVZNU', 'f15852de-891b-467d-8e61-75f046121db3', NULL, 0, 0, NULL, 1, 0),
('40c3d855-6673-4337-8e6c-93c204c3dc5b', 'Carlos Carrara', 1, '2026-11-17 13:50:43.978691', 'carloscarrara2008@gmail.com', 'CARLOSCARRARA2008@GMAIL.COM', 'carloscarrara2008@gmail.com', 'CARLOSCARRARA2008@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAEDrtIdmP7+kJQWmTZl7DKdCZqNIuR75KUTda7u1RDQ9rtroKb2GkkvX88EIEI+AM9g==', '67UGVELFAUEYQTZRVVJF36I226BB7B5R', 'e3335022-ab76-43fa-a10d-84751f6b0e9a', NULL, 0, 0, NULL, 1, 0),
('8fd4f688-49cb-4d4e-94de-4c1522047764', 'Maria Coelho', 1, '2026-11-17 14:01:51.852002', 'mariacoelhodias94@gmail.com', 'MARIACOELHODIAS94@GMAIL.COM', 'mariacoelhodias94@gmail.com', 'MARIACOELHODIAS94@GMAIL.COM', 0, 'AQAAAAIAAYagAAAAEHKh3AjAAu4TRhftSxaSFi7RSt4wJbYf2zZhvDwqSX7JYYet47EaL3ArkxyMdn5uNg==', 'LF2SHBAB7WQLAEEGWD7U4OHSH6I7NACU', '0510685e-1800-41a5-8879-c7d723e44819', NULL, 0, 0, NULL, 1, 0);

-- --------------------------------------------------------

--
-- Estrutura para tabela `aspnetusertokens`
--

CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) NOT NULL,
  `LoginProvider` varchar(255) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Value` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estrutura para tabela `autoresdestaque`
--

CREATE TABLE `autoresdestaque` (
  `Id` int(11) NOT NULL,
  `Nome` varchar(120) NOT NULL,
  `Descricao` varchar(500) DEFAULT NULL,
  `Imagem` varchar(300) DEFAULT NULL,
  `Ativo` tinyint(1) NOT NULL,
  `DataCadastro` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `autoresdestaque`
--

INSERT INTO `autoresdestaque` (`Id`, `Nome`, `Descricao`, `Imagem`, `Ativo`, `DataCadastro`) VALUES
(1, 'Clarice Lispector', 'Referência na literatura introspectiva e existencialista.', '/img/autores/87ca43a29fd0428abd0abccd095b9fae.png', 1, '2026-11-17 13:28:07.155928'),
(2, 'Ali Hazelwood', 'Referência em comédias românticas contemporâneas.', '/img/autores/707b548335314df0a3c2c01e8cb6e9f2.webp', 1, '2026-11-17 13:30:40.828598'),
(3, 'Stephen King', 'Referência mundial na literatura de terror.', '/img/autores/25b627f05ade48d9a1bfba712a79242f.jpg', 1, '2026-11-17 13:31:43.920818'),
(4, 'Raphael Montes', 'Referência brasileira em suspense, terror e mistério.', '/img/autores/f485b068035048fb891dbf00947f2e1b.jpg', 1, '2026-11-17 13:32:57.709255'),
(5, 'Agatha Christie', 'Referência mundial em romances policiais.', '/img/autores/75fcf77eb5ef4595ab4045c09640a8ba.jpg', 1, '2026-11-18 16:42:31.326860');

-- --------------------------------------------------------

--
-- Estrutura para tabela `banners`
--

CREATE TABLE `banners` (
  `Id` int(11) NOT NULL,
  `Titulo` varchar(120) NOT NULL,
  `Descricao` varchar(300) DEFAULT NULL,
  `Imagem` varchar(300) NOT NULL,
  `Link` varchar(300) DEFAULT NULL,
  `Ativo` tinyint(1) NOT NULL,
  `DataCadastro` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `banners`
--

INSERT INTO `banners` (`Id`, `Titulo`, `Descricao`, `Imagem`, `Link`, `Ativo`, `DataCadastro`) VALUES
(16, 'ㅤ', NULL, '/img/banners/01d3d9810b5741259127cef950ff66b7.png', NULL, 1, '2026-11-18 17:08:45.862412'),
(18, 'ㅤ', NULL, '/img/banners/72499df691204ad78b438b3820bcd65b.png', NULL, 1, '2026-11-18 17:15:37.000292'),
(19, 'ㅤ', NULL, '/img/banners/2de3fb445f624b30826667d96bbb2858.png', NULL, 1, '2026-11-18 17:26:44.453443');

-- --------------------------------------------------------

--
-- Estrutura para tabela `destaquesmes`
--

CREATE TABLE `destaquesmes` (
  `Id` int(11) NOT NULL,
  `Mes` int(11) NOT NULL,
  `Ano` int(11) NOT NULL,
  `LivroId` int(11) NOT NULL,
  `DataDefinicao` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `destaquesmes`
--

INSERT INTO `destaquesmes` (`Id`, `Mes`, `Ano`, `LivroId`, `DataDefinicao`) VALUES
(1, 11, 2026, 38, '2026-11-06 12:27:32.978910');

-- --------------------------------------------------------

--
-- Estrutura para tabela `favoritos`
--

CREATE TABLE `favoritos` (
  `Id` int(11) NOT NULL,
  `UsuarioId` varchar(255) NOT NULL,
  `LivroId` int(11) NOT NULL,
  `DataAdicionado` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `favoritos`
--

INSERT INTO `favoritos` (`Id`, `UsuarioId`, `LivroId`, `DataAdicionado`) VALUES
(1, '0fe93d38-fe35-44eb-8178-71cdffc22a52', 34, '2026-11-06 12:37:59.854539'),
(2, '0fe93d38-fe35-44eb-8178-71cdffc22a52', 1, '2026-11-06 12:38:10.039680'),
(3, '0fe93d38-fe35-44eb-8178-71cdffc22a52', 38, '2026-11-06 12:41:46.929668'),
(4, '40c3d855-6673-4337-8e6c-93c204c3dc5b', 53, '2026-11-17 13:54:17.029906'),
(5, '8fd4f688-49cb-4d4e-94de-4c1522047764', 33, '2026-11-17 14:11:50.430304'),
(6, '8fd4f688-49cb-4d4e-94de-4c1522047764', 99, '2026-11-17 14:12:09.659984'),
(7, '8fd4f688-49cb-4d4e-94de-4c1522047764', 76, '2026-11-17 14:18:42.162391'),
(8, '0e8e1ca1-61f0-4170-b8f2-35295c667c1e', 108, '2026-11-18 17:46:40.045565');

-- --------------------------------------------------------

--
-- Estrutura para tabela `livros`
--

CREATE TABLE `livros` (
  `Id` int(11) NOT NULL,
  `Titulo` varchar(200) NOT NULL,
  `Autor` varchar(150) NOT NULL,
  `Genero` varchar(60) NOT NULL,
  `Sinopse` text NOT NULL,
  `Capa` varchar(300) DEFAULT NULL,
  `DataCadastro` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `livros`
--

INSERT INTO `livros` (`Id`, `Titulo`, `Autor`, `Genero`, `Sinopse`, `Capa`, `DataCadastro`) VALUES
(1, 'Dom Casmurro', 'Machado de Assis', 'Romance', 'Bentinho relembra sua vida e o amor por Capitu, levantando a dúvida que atravessa gerações: houve ou não traição?', '/img/livros/3036761f791e4dac8552c820bcf8e8a2.jpg', '2026-11-06 11:10:59.033714'),
(2, 'O Hobbit', 'J.R.R. Tolkien', 'Fantasia', 'Bilbo Bolseiro deixa a tranquilidade do Condado para acompanhar anões e um mago em busca de um tesouro guardado por um dragão.', '/img/livros/3d6984871dc547e6aef05b50e71b2f09.jpg', '2026-11-06 11:10:59.033847'),
(3, '1984', 'George Orwell', 'Ficção', 'Em um Estado totalitário que vigia cada passo, Winston Smith ousa questionar o Grande Irmão.', '/img/livros/8d8f730dfee74e2594b13f297d9d05d2.jpg', '2026-11-06 11:10:59.033847'),
(4, 'A Hipótese do Amor', 'Ali Hazelwood', 'Romance', 'Uma doutoranda finge namorar um professor temido para convencer a melhor amiga, e a farsa sai do controle.', '/img/livros/b668c2ee5c38407d8bd17bd3cf517570.jpg', '2026-11-06 11:10:59.033847'),
(5, 'Uma Família Feliz', 'Raphael Montes', 'Terror', 'Por trás da aparência de família perfeita, segredos perturbadores começam a vir à tona.', '/img/livros/967645f235624a5fb15539c022a7d0dc.jpg', '2026-11-06 11:10:59.033847'),
(6, 'Orgulho e Preconceito', 'Jane Austen', 'Romance', 'Elizabeth Bennet e o reservado Sr. Darcy se conhecem em meio às rígidas convenções sociais da Inglaterra do século XIX. Entre julgamentos precipitados, orgulho, diferenças de classe e interferências familiares, os dois precisam rever suas certezas antes de reconhecerem o que realmente sentem.', '/img/livros/16f427fd4c9147d5a0ac9f08a0a12038.jpg', '2026-11-06 11:29:09.834774'),
(7, 'Jane Eyre', 'Charlotte Brontë', 'Romance', 'Órfã e criada em condições difíceis, Jane Eyre torna-se governanta em Thornfield Hall, onde conhece o misterioso Sr. Rochester. A aproximação entre os dois é marcada por segredos, conflitos morais e pelo desejo de Jane de preservar sua independência e dignidade.', '/img/livros/4e278590697847be9539784114bda480.jpg', '2026-11-06 11:31:32.030504'),
(8, 'Persuasão', 'Jane Austen', 'Romance', 'Anne Elliot foi convencida a abandonar o homem que amava por ele não possuir posição social adequada. Anos depois, o capitão Wentworth retorna bem-sucedido, e Anne precisa lidar com arrependimentos, sentimentos antigos e a possibilidade de uma segunda chance.', '/img/livros/42b89b473c6d4658a276debedd1db185.jpg', '2026-11-06 11:32:01.917946'),
(9, 'O Morro dos Ventos Uivantes', 'Emily Brontë', 'Romance', 'A ligação intensa entre Catherine Earnshaw e Heathcliff atravessa diferenças sociais, escolhas dolorosas e gerações inteiras. Mais do que uma história de amor, o romance mostra como obsessão, orgulho e vingança podem transformar a vida de todos ao redor.', '/img/livros/b30814f161174b1b8036f2afb83f500e.jpg', '2026-11-06 11:32:26.803995'),
(10, 'Razão e Sensibilidade', 'Jane Austen', 'Romance', 'As irmãs Elinor e Marianne Dashwood enfrentam dificuldades financeiras e desilusões amorosas. Enquanto uma procura agir com prudência e autocontrole, a outra se entrega aos sentimentos, e ambas aprendem a equilibrar sensibilidade, razão e maturidade.', '/img/livros/39f4872120ea439fad94071bc6b2d541.jpg', '2026-11-06 11:32:52.509890'),
(11, 'O Diário de uma Paixão', 'Nicholas Sparks', 'Romance', 'Noah e Allie se apaixonam durante a juventude, mas são separados pela família e pelas diferenças sociais. Anos depois, o reencontro faz ressurgir sentimentos profundos e coloca os dois diante de escolhas que podem mudar suas vidas para sempre.', '/img/livros/828b4e58bc72410ea53701d8b31d57f1.jpg', '2026-11-06 11:33:27.829615'),
(12, 'Como Eu Era Antes de Você', 'Jojo Moyes', 'Romance', 'Louisa Clark aceita trabalhar como cuidadora de Will Traynor, cuja vida mudou completamente após um acidente. O convívio aproxima duas pessoas muito diferentes e provoca reflexões sobre amor, liberdade, escolhas pessoais e o valor de cada experiência.', '/img/livros/c4f7787a90d841a7b5c87096c2b60bf3.jpg', '2026-11-06 11:34:00.660245'),
(13, 'A Culpa é das Estrelas', 'John Green', 'Romance', 'Hazel e Augustus se conhecem em um grupo de apoio para jovens com câncer. Entre humor, livros, viagens e incertezas, eles constroem uma relação intensa que mostra como o amor pode dar significado até aos momentos mais difíceis.', '/img/livros/3704f30ca418478f805d27cbeb2d4936.jpg', '2026-11-06 11:34:26.544658'),
(14, 'Os Sete Maridos de Evelyn Hugo', 'Taylor Jenkins Reid', 'Romance', 'A lendária atriz Evelyn Hugo escolhe uma jornalista desconhecida para registrar sua verdadeira história. Ao relembrar a carreira, os casamentos e os sacrifícios que fez, ela revela uma trajetória marcada por ambição, segredos e um amor mantido longe dos holofotes.', '/img/livros/9208f5b6b84c4d2184c19e3fd05b9aac.jpg', '2026-11-06 11:35:08.617961'),
(15, 'Teto para Dois', 'Beth O’Leary', 'Romance', 'Tiffy e Leon dividem o mesmo apartamento e a mesma cama, mas em horários diferentes, sem se conhecerem pessoalmente. A comunicação por bilhetes cria uma amizade inesperada e, aos poucos, os dois passam a ocupar um espaço cada vez maior na vida um do outro.', '/img/livros/3d87da52e644460aa90d53255c8bdbe0.jpg', '2026-11-06 11:35:50.739789'),
(16, 'Vermelho, Branco e Sangue Azul', 'Casey McQuiston', 'Romance', 'O filho da presidente dos Estados Unidos e um príncipe britânico precisam fingir amizade após um incidente público. A aproximação planejada para proteger suas imagens se transforma em um vínculo verdadeiro, capaz de desafiar expectativas familiares e responsabilidades públicas.', '/img/livros/b7287eb355c445cf9aa72d3c07b543a7.jpg', '2026-11-06 11:36:23.847538'),
(17, 'Pessoas Normais', 'Sally Rooney', 'Romance', 'Marianne e Connell crescem na mesma cidade irlandesa, mas ocupam posições sociais muito diferentes. A relação entre eles muda ao longo dos anos, revelando dificuldades de comunicação, inseguranças e a maneira como duas pessoas podem influenciar profundamente uma à outra.', '/img/livros/d4d68f5682f44c8e889e60db4eac011b.jpg', '2026-11-06 11:36:51.687183'),
(18, 'O Amor nos Tempos do Cólera', 'Gabriel García Márquez', 'Romance', 'Florentino Ariza espera por décadas para reencontrar Fermina Daza, seu amor da juventude. Em meio a casamentos, envelhecimento e mudanças sociais, o romance examina as muitas formas que o amor pode assumir ao longo de uma vida.', '/img/livros/f19e0c11a98a4fd5a0538a354d74e9b1.jpg', '2026-11-06 11:37:21.248550'),
(19, 'A Cinco Passos de Você', 'Rachael Lippincott', 'Romance', 'Stella e Will são adolescentes com fibrose cística e precisam manter distância para evitar riscos à saúde. A aproximação emocional entre eles transforma a regra de segurança em um doloroso obstáculo e faz ambos repensarem limites e prioridades.', '/img/livros/bf92581c248145a4bdbaeed6e1a2f771.webp', '2026-11-06 11:38:10.515551'),
(20, 'Mil Beijos de Garoto', 'Tillie Cole', 'Romance', 'Natasha e Daniel se encontram em Nova York durante um dia decisivo para ambos. Enquanto ela tenta impedir a deportação da família e ele enfrenta expectativas familiares, uma sequência de coincidências aproxima dois jovens com visões muito diferentes sobre destino e amor.', '/img/livros/c51497e1f4014dcd8670b422a8462041.jpg', '2026-11-06 11:38:43.398868'),
(21, 'A Última Carta de Amor', 'Jojo Moyes', 'Romance', 'Uma jornalista encontra antigas cartas de amor e começa a investigar a história de um relacionamento secreto ocorrido décadas antes. A busca pelo passado se conecta à sua própria vida, revelando escolhas, perdas e sentimentos que sobreviveram ao tempo.', '/img/livros/431d123e60e8429c910d4a49294d96a2.jpg', '2026-11-06 11:39:19.214297'),
(22, 'A Sociedade do Anel', 'J. R. R. Tolkien', 'Fantasia', 'Frodo recebe a missão de destruir um anel capaz de dar poder absoluto ao inimigo Sauron. Acompanhado por amigos e aliados, inicia uma viagem perigosa por territórios ameaçados, enquanto a guerra se aproxima da Terra-média.', '/img/livros/9f97f11544e84b05a721ab5253b90f6a.jpg', '2026-11-06 11:39:51.894740'),
(23, 'Harry Potter e a Pedra Filosofal', 'J. K. Rowling', 'Fantasia', 'Harry descobre aos onze anos que é bruxo e começa a estudar em Hogwarts. Entre novas amizades, aulas de magia e segredos escondidos no castelo, ele se aproxima da verdade sobre seus pais e sobre o inimigo que marcou sua infância.', '/img/livros/2235cd9786d14ede9c2189ef82435b26.jpg', '2026-11-06 11:40:19.200672'),
(24, 'O Leão, a Feiticeira e o Guarda-Roupa', 'C. S. Lewis', 'Fantasia', 'Quatro irmãos atravessam um guarda-roupa e chegam ao reino de Nárnia, preso em um inverno sem fim. Ao lado do leão Aslam, eles enfrentam a Feiticeira Branca e descobrem o papel que possuem na libertação daquele mundo.', '/img/livros/7c293280f078454e96d30b4bd129f284.jpg', '2026-11-06 11:41:12.047547'),
(25, 'O Nome do Vento', 'Patrick Rothfuss', 'Fantasia', 'Kvothe, agora vivendo anonimamente, decide narrar a verdadeira história de sua vida. Ele recorda a infância entre artistas, a perda da família, os anos de sobrevivência e sua entrada em uma universidade onde aprende magia e procura respostas.', '/img/livros/425fb03b0c374afb943ce00969cca8e9.jpg', '2026-11-06 11:41:37.629485'),
(26, 'A Guerra dos Tronos', 'George R. R. Martin', 'Fantasia', 'Grandes famílias disputam o poder nos Sete Reinos enquanto antigas ameaças ressurgem além da Muralha. Intrigas políticas, lealdades frágeis e diferentes pontos de vista constroem uma fantasia épica em que nenhuma posição está segura.', '/img/livros/03d61ffe7e8c43fca50c3ee0dc551455.jpg', '2026-11-06 11:42:10.669650'),
(27, 'Mistborn: O Império Final', 'Brandon Sanderson', 'Fantasia', 'Em um mundo coberto por cinzas, um governante imortal domina a população há séculos. Vin, uma jovem com poderes raros, une-se a um grupo de rebeldes que planeja um golpe ousado capaz de derrubar o império.', '/img/livros/55de7e99bed045219b46509f5f149755.jpg', '2026-11-06 11:42:43.645615'),
(28, 'O Caminho dos Reis', 'Brandon Sanderson', 'Fantasia', 'Em Roshar, tempestades devastadoras moldam a vida e a guerra. As trajetórias de um soldado escravizado, uma jovem estudiosa e um comandante atormentado convergem enquanto antigos poderes e ameaças esquecidas começam a retornar.', '/img/livros/72177c6fd727445c96db56edd52abca8.jpg', '2026-11-06 11:43:18.456225'),
(29, 'A Roda do Tempo: O Olho do Mundo', 'Robert Jordan', 'Fantasia', 'A chegada de uma mulher misteriosa muda a vida de jovens de uma aldeia isolada. Perseguidos por forças sombrias, eles iniciam uma jornada que revela profecias, poderes e a possível volta de uma figura destinada a salvar ou destruir o mundo.', '/img/livros/61bc7495869e4119b948a7843645e20b.jpg', '2026-11-06 11:43:46.106334'),
(30, 'Eragon', 'Christopher Paolini', 'Fantasia', 'Eragon encontra uma pedra que, na verdade, é um ovo de dragão. Ao criar um vínculo com a criatura Saphira, torna-se alvo de um império cruel e inicia seu treinamento como Cavaleiro de Dragão.', '/img/livros/cc02da1e02844cf4902e6e0aa6d30060.jpg', '2026-11-06 11:44:09.569012'),
(31, 'Six of Crows: Sangue e Mentiras', 'Leigh Bardugo', 'Fantasia', 'Kaz Brekker reúne seis jovens habilidosos para realizar um roubo considerado impossível. O grupo precisa invadir uma fortaleza impenetrável, enfrentar antigos traumas e decidir até onde pode confiar nos próprios companheiros.', '/img/livros/114bb4c5c2eb40878a0d3d7e67b665ad.webp', '2026-11-06 11:44:36.847264'),
(32, 'Percy Jackson e o Ladrão de Raios', 'Rick Riordan', 'Fantasia', 'Percy descobre que é filho de um deus grego e é acusado de roubar o raio de Zeus. Para impedir uma guerra entre os deuses, ele viaja pelos Estados Unidos ao lado de novos amigos, enfrentando monstros e armadilhas mitológicas.', '/img/livros/62c4b7f42828497a99687928571e208a.jpg', '2026-11-06 11:45:02.474309'),
(33, 'Coraline', 'Neil Gaiman', 'Fantasia', 'Ao atravessar uma porta em sua nova casa, Coraline encontra uma versão aparentemente perfeita de sua família. Logo percebe que aquele mundo esconde intenções perigosas e precisa usar inteligência e coragem para salvar a si mesma e aos outros.', '/img/livros/594d7a4ef48a42c29cae800306d8ca16.jpg', '2026-11-06 11:45:30.608457'),
(34, 'A Vida Invisível de Addie LaRue', 'V. E. Schwab', 'Fantasia', 'Addie faz um acordo para escapar de uma vida que não deseja, mas recebe a condenação de ser esquecida por todos. Séculos depois, ela encontra alguém capaz de se lembrar dela e passa a questionar as regras do pacto.', '/img/livros/49332dc4b70c4479afcb1cbc43c66460.jpg', '2026-11-06 11:46:28.173914'),
(35, 'A Rainha Vermelha', 'Victoria Aveyard', 'Fantasia', 'Mare vive em uma sociedade dividida pelo sangue: vermelhos comuns e prateados com poderes. Ao demonstrar uma habilidade impossível, é levada ao palácio e torna-se peça de um jogo político entre rebelião, mentira e sobrevivência.', '/img/livros/875f2fc919e14e638b98f26877476306.jpg', '2026-11-06 11:47:16.084212'),
(36, 'Trono de Vidro', 'Sarah J. Maas', 'Fantasia', 'Celaena, uma jovem assassina, recebe a chance de conquistar a liberdade ao participar de uma competição real. Enquanto enfrenta adversários, acontecimentos sombrios no castelo revelam uma ameaça que ultrapassa o torneio.', '/img/livros/ca68d545989b43699e4aca54ab51acc2.jpg', '2026-11-06 11:47:58.908887'),
(37, 'Quarta Asa', 'Rebecca Yarros', 'Fantasia', 'Violet é obrigada a ingressar em uma academia militar onde candidatos treinam para se tornar cavaleiros de dragão. Em um ambiente mortal, ela depende de inteligência, alianças e coragem para sobreviver e descobrir segredos ocultos pelo reino.', '/img/livros/b9def304435143f7955c92ce9246cafb.jpg', '2026-11-06 11:48:26.858493'),
(38, 'Duna', 'Frank Herbert', 'Ficção', 'Paul Atreides muda-se para Arrakis, planeta desértico e única fonte da especiaria mais valiosa do universo. Uma traição destrói sua família e o conduz a povos do deserto, profecias e conflitos políticos de escala interplanetária.', '/img/livros/afcac0b1c1624f69948785aeabac4bf5.jpg', '2026-11-06 11:48:55.037719'),
(39, 'O Conto da Aia', 'Margaret Atwood', 'Ficção', 'Em Gilead, mulheres perderam direitos e são classificadas segundo sua função social. Offred, obrigada a servir como aia, narra a vida sob o regime enquanto preserva lembranças do passado e procura pequenas formas de resistência.', '/img/livros/6db421fbe258417f94017b7f97b253a4.jpg', '2026-11-06 11:49:17.307004'),
(40, 'Perdido em Marte', 'Andy Weir', 'Ficção', 'Dado como morto e abandonado em Marte, o astronauta Mark Watney precisa sobreviver com recursos limitados. Usando ciência, engenharia e muita persistência, ele tenta produzir alimento, restabelecer comunicação e criar uma possibilidade de resgate.', '/img/livros/40df69e8b8f846c3945fe77489ea522b.jpg', '2026-11-06 11:49:39.368146'),
(41, 'Jogador Número 1', 'Ernest Cline', 'Ficção', 'Em um futuro marcado por crise econômica, o mundo virtual OASIS oferece estudo, trabalho e entretenimento. Wade entra em uma competição por uma herança bilionária, mas a disputa envolve adversários dispostos a controlar toda a plataforma.', '/img/livros/55f8d0acce2d49f0b997b391c44bdc51.jpg', '2026-11-06 11:50:07.621431'),
(42, 'Admirável Mundo Novo', 'Aldous Huxley', 'Ficção', 'A sociedade é organizada por castas, condicionamento psicológico e consumo constante. Quando um jovem criado fora desse sistema chega ao centro da civilização, seu olhar revela o custo da estabilidade obtida pela eliminação da liberdade e da individualidade.', '/img/livros/b8360881f63b4645be4ff0443011c83e.jpg', '2026-11-06 11:50:38.846591'),
(43, 'Fahrenheit 451', 'Ray Bradbury', 'Ficção', 'Guy Montag trabalha queimando livros em uma sociedade que rejeita reflexão e pensamento crítico. O contato com pessoas inquietas e ideias proibidas o leva a questionar o próprio trabalho e o mundo superficial em que vive.', '/img/livros/5f580d62f901445d9874a61a64604f49.jpg', '2026-11-06 11:51:05.081894'),
(44, 'Fundação', 'Isaac Asimov', 'Ficção', 'Hari Seldon desenvolve uma ciência capaz de prever o comportamento de grandes populações e descobre a queda iminente do Império Galáctico. Para reduzir séculos de caos, cria uma fundação destinada a preservar conhecimento e orientar o futuro.', '/img/livros/0fdb3597904a4004b4e118f9fbb22969.jpg', '2026-11-06 11:51:41.675198'),
(45, 'Eu, Robô', 'Isaac Asimov', 'Ficção', 'Uma coletânea de histórias investiga a convivência entre seres humanos e robôs guiados por leis de segurança. Cada caso apresenta dilemas lógicos e morais que revelam como instruções aparentemente perfeitas podem produzir resultados inesperados.', '/img/livros/be291f6d1f1d4781b82563f0738710d3.jpg', '2026-11-06 11:52:06.228588'),
(46, 'A Mão Esquerda da Escuridão', 'Ursula K. Le Guin', 'Ficção', 'Um emissário humano chega ao planeta Gethen para propor uma aliança. Ao tentar compreender uma sociedade sem papéis fixos de gênero, enfrenta disputas políticas, diferenças culturais e uma difícil jornada de confiança.', '/img/livros/ef95af52c0f14a7cb05ab6fc09fa426f.jpg', '2026-11-06 11:52:35.443800'),
(47, 'O Homem do Castelo Alto', 'Philip K. Dick', 'Ficção', 'Em uma realidade alternativa, as potências do Eixo venceram a Segunda Guerra Mundial e dividiram os Estados Unidos. Personagens comuns vivem sob ocupação enquanto um livro proibido imagina um mundo diferente e ameaça certezas políticas.', '/img/livros/5b4e2eb0d09b41789dea502f64263b8c.jpg', '2026-11-06 11:55:46.815683'),
(48, 'Estação Onze', 'Emily St. John Mandel', 'Ficção', 'Após uma pandemia devastadora, uma companhia itinerante mantém teatro e música vivos entre comunidades sobreviventes. A narrativa conecta pessoas antes e depois do colapso e mostra por que arte, memória e vínculos continuam essenciais.', '/img/livros/d5b327a728b14d5d99b6f229731b2b37.jpg', '2026-11-06 11:56:21.441977'),
(49, 'Flores para Algernon', 'Daniel Keyes', 'Ficção', 'Charlie Gordon participa de uma experiência que aumenta rapidamente sua inteligência. Enquanto sua percepção do mundo se transforma, ele revisita relações, preconceitos e lembranças, descobrindo que conhecimento não elimina solidão nem sofrimento.', '/img/livros/e1ec1004189a41b4ba9f72fd4fe117bd.jpg', '2026-11-06 11:56:57.894808'),
(50, 'A Longa Viagem a um Pequeno Planeta Hostil', 'Becky Chambers', 'Ficção', 'Uma tripulação diversa atravessa o espaço para construir uma rota entre sistemas. A convivência durante a viagem destaca culturas, diferenças, amizades e os desafios de formar uma comunidade em ambientes desconhecidos.', '/img/livros/b7facde60e894d3fb92cff221e3ff4a7.jpg', '2026-11-06 11:57:24.920428'),
(51, 'Aniquilação', 'Jeff VanderMeer', 'Ficção', 'Quatro cientistas entram na Área X, região isolada onde a natureza parece obedecer a regras próprias. A expedição encontra sinais de missões anteriores e fenômenos que ameaçam suas identidades e a compreensão do mundo.', '/img/livros/7a0ce1856a654b42bc8e0c11a3b88141.jpg', '2026-11-06 11:57:50.411680'),
(52, 'Drácula', 'Bram Stoker', 'Terror', 'Por meio de cartas e diários, um grupo acompanha a chegada do conde Drácula à Inglaterra. Ao perceberem sua natureza e seus planos, os personagens unem conhecimento, coragem e antigas tradições para impedir que sua influência se espalhe.', '/img/livros/ececb139df2f4a2599f04a9cd710e74a.jpg', '2026-11-06 11:59:12.442833'),
(53, 'Frankenstein', 'Mary Shelley', 'Terror', 'Victor Frankenstein descobre uma maneira de criar vida, mas rejeita o ser que produziu. Abandonada e solitária, a criatura busca compreensão e depois vingança, enquanto criador e criação são consumidos pelas consequências de suas escolhas.', '/img/livros/b0c480f5cdc2416ebddfd0b970da46a1.webp', '2026-11-06 11:59:38.664620'),
(54, 'O Iluminado', 'Stephen King', 'Terror', 'Jack Torrance aceita cuidar de um hotel isolado durante o inverno e leva a família com ele. O filho Danny percebe presenças no local, enquanto forças sobrenaturais exploram as fraquezas de Jack e ameaçam todos.', '/img/livros/80dc66cb0d374fc9a526be1168d3e0cc.jpg', '2026-11-06 12:00:11.751318'),
(55, 'It: A Coisa', 'Stephen King', 'Terror', 'Sete amigos enfrentam, na infância, uma entidade que desperta periodicamente na cidade de Derry. Décadas depois, precisam retornar para cumprir uma promessa e confrontar novamente a criatura que assume a forma de seus maiores medos.', '/img/livros/9c70708a7b56492cb5ba428ca8312464.jpg', '2026-11-06 12:00:39.380848'),
(56, 'A Assombração da Casa da Colina', 'Shirley Jackson', 'Terror', 'Quatro pessoas passam uma temporada em uma casa conhecida por fenômenos inexplicáveis. Sons, mensagens e acontecimentos estranhos afetam principalmente Eleanor, cuja fragilidade parece se misturar à presença perturbadora do lugar.', '/img/livros/23e26df5eb2040fc9dfc17a166b1d0be.jpg', '2026-11-06 12:01:04.102098'),
(57, 'O Exorcista', 'William Peter Blatty', 'Terror', 'Uma menina começa a apresentar mudanças físicas e comportamentais que desafiam explicações médicas. Sua mãe busca a ajuda de religiosos, e o confronto que se segue coloca fé, dúvida e resistência psicológica em primeiro plano.', '/img/livros/db5b2686f8774670b9935fa8a518ad33.jpg', '2026-11-06 12:01:32.675397'),
(58, 'O Bebê de Rosemary', 'Ira Levin', 'Terror', 'Rosemary muda-se com o marido para um edifício elegante e cercado por histórias inquietantes. Quando engravida, a atenção excessiva dos vizinhos e o comportamento do marido fazem surgir dúvidas sobre o que realmente está sendo planejado.', '/img/livros/622f61abc82b443aaa8339e34b646019.jpg', '2026-11-06 12:02:01.613596'),
(59, 'A Volta do Parafuso', 'Henry James', 'Terror', 'Uma jovem governanta é contratada para cuidar de duas crianças em uma propriedade isolada. Aparições e comportamentos estranhos criam uma narrativa ambígua em que não é fácil distinguir ameaça sobrenatural, imaginação e medo.', '/img/livros/32447312f0b54dc0b6f8b0a5c39916a2.jpg', '2026-11-06 12:02:24.946610'),
(60, 'O Cemitério', 'Stephen King', 'Terror', 'Uma família se muda para perto de uma estrada perigosa e de um antigo cemitério com um poder perturbador. Diante da perda, o desejo de desfazer a morte conduz a decisões que transformam o luto em horror.', '/img/livros/344069ae1e0246078f563781e19ca268.jpg', '2026-11-06 12:02:47.609963'),
(61, 'Carrie, a Estranha', 'Stephen King', 'Terror', 'Carrie é uma adolescente isolada e humilhada pela mãe e pelos colegas, mas possui poderes telecinéticos. Uma tentativa de inclusão durante o baile escolar termina em crueldade e desencadeia consequências devastadoras.', '/img/livros/62213469ca3e490eb0584a8055d47e6e.jpg', '2026-11-06 12:03:12.543439'),
(62, 'Caixa de Pássaros', 'Josh Malerman', 'Terror', 'Uma presença desconhecida leva pessoas à loucura quando é vista. Malorie tenta sobreviver com duas crianças em um mundo onde sair exige vendas nos olhos, silêncio e confiança em sentidos limitados.', '/img/livros/4300deea11d7423ab3dcae0795bedcc5.webp', '2026-11-06 12:03:48.565988'),
(63, 'O Homem de Giz', 'C. J. Tudor', 'Terror', 'Na infância, um grupo de amigos usava desenhos de giz como código secreto, até que um símbolo os levou a uma descoberta trágica. Anos depois, novas mensagens reabrem o mistério e antigas suspeitas.', '/img/livros/d74d875e5acb4448beb7d43bc9df0465.jpg', '2026-11-06 12:04:15.912843'),
(64, 'Saboroso Cadáver', 'Agustina Bazterrica', 'Terror', 'Após uma doença tornar o consumo de animais impossível, a sociedade normaliza a criação de seres humanos como alimento. Um funcionário da indústria começa a questionar a linguagem, as regras e a violência escondida pela rotina.', '/img/livros/eda3ecf3ab0b45f7a4a048daa199917d.jpg', '2026-11-06 12:04:42.102572'),
(65, 'O Vilarejo', 'Raphael Montes', 'Terror', 'Sete histórias interligadas revelam acontecimentos sombrios em um vilarejo isolado. A cada narrativa, relações entre os moradores e antigas escolhas mostram como crueldade, culpa e medo podem atravessar gerações.', '/img/livros/13e5f0dd06974d44b56096d3066e0b6e.jpg', '2026-11-06 12:05:10.334065'),
(66, 'A Paciente Silenciosa', 'Alex Michaelides', 'Terror', 'A pintora Alicia mata o marido e nunca mais fala. Um psicoterapeuta obcecado pelo caso tenta romper o silêncio, mas sua investigação revela camadas de manipulação, memória e segredos pessoais.', '/img/livros/548400e8c1db474e93b3a14150d64cf8.jpg', '2026-11-06 12:06:00.067117'),
(67, 'Bom Dia, Verônica', 'Raphael Montes e Ilana Casoy', 'Terror', 'Uma escrivã de polícia testemunha um acontecimento traumático e decide investigar casos ignorados por seus superiores. Ao seguir pistas até uma rede de violência, coloca a própria segurança em risco.', '/img/livros/f0c6aecd409548e78a95f95232fb21c0.jpg', '2026-11-06 12:06:24.183219'),
(68, 'Iracema', 'Iracema', 'Literatura brasileira', 'Romance indianista que narra o amor entre a indígena Iracema e Martim.', '/img/livros/8b4c8c54b83341c38b1a6fc52b479455.jpg', '2026-11-06 14:07:09.323358'),
(69, 'O Cortiço', 'Aluísio Azevedo', 'Literatura brasileira', 'Retrata a vida em um cortiço carioca e os impactos do meio social.', '/img/livros/d59e26840a0c4966821dbe1b844aa4b7.jpg', '2026-11-06 14:07:33.273959'),
(70, 'Memórias Póstumas de Brás Cubas', 'Machado de Assis', 'Literatura brasileira', 'Narrativa irônica feita por um defunto autor.', '/img/livros/07c3c5b87e34420f918c2f3ba09e7968.webp', '2026-11-06 14:08:06.659594'),
(71, 'Dom Casmurro', 'Machado de Assis', 'Literatura brasileira', 'Bentinho relembra sua vida e questiona a fidelidade de Capitu.', '/img/livros/be30a4c9325f4c90a135fde5a9ab5aa6.jpg', '2026-11-06 14:08:47.153015'),
(72, 'Quincas Borba', 'Machado de Assis', 'Literatura brasileira', 'Crítica à ambição humana por meio do Humanitismo.', '/img/livros/331e1fcd584b4a22b868e43a105e4ed4.jpg', '2026-11-06 14:09:27.654933'),
(73, 'Vidas Secas', 'Graciliano Ramos', 'Literatura brasileira', 'Família sertaneja luta contra a seca.', '/img/livros/5b9cada3704d4d04ab481b7c58390593.jpg', '2026-11-06 14:09:50.223141'),
(74, 'São Bernardo', 'Graciliano Ramos', 'Literatura brasileira', 'História de ascensão e fracasso emocional de Paulo Honório.', '/img/livros/1ec6685ffc034d5dbac7dd9541fe8da1.jpg', '2026-11-06 14:10:18.675247'),
(75, 'Capitães da Areia', 'Jorge Amado', 'Literatura brasileira', 'Meninos de rua enfrentam a exclusão social.', '/img/livros/ee7de9dd167245829993cd7f8ac75eeb.jpg', '2026-11-06 14:10:50.819485'),
(76, 'A Hora da Estrela', 'Clarice Lispector', 'Literatura brasileira', 'A trajetória da jovem Macabéa.', '/img/livros/dad4062600184d7a8c14bdeac067d31e.jpg', '2026-11-06 14:11:27.812563'),
(77, 'Laços de Família', 'Clarice Lispector', 'Literatura brasileira', 'Contos sobre relações familiares.', '/img/livros/6bb5504775bb4cd584129fc0bb3f5e27.jpg', '2026-11-06 14:11:54.686295'),
(78, 'Sagarana', 'Guimarães Rosa', 'Literatura brasileira', 'Contos ambientados no sertão mineiro.', '/img/livros/fc618a831161474881b13bbddda953f1.jpg', '2026-11-06 14:12:27.462360'),
(79, 'Senhora', 'José de Alencar', 'Literatura brasileira', 'Crítica ao casamento por interesse.', '/img/livros/decf889112c445bcb2dd017fa0d808c7.jpg', '2026-11-06 14:13:02.380813'),
(80, 'Lucíola', 'José de Alencar', 'Literatura brasileira', 'Amor e preconceito social.', '/img/livros/c457979ddf7a4707b195f53d38a7d5b5.jpg', '2026-11-06 14:13:30.247843'),
(81, 'Triste Fim de Policarpo Quaresma', 'Lima Barreto', 'Literatura brasileira', 'Sátira ao nacionalismo excessivo.', '/img/livros/53aece876e60429da9a015a83dfcc602.jpg', '2026-11-06 14:13:55.821086'),
(82, 'Os Sertões', 'Euclides da Cunha', 'Literatura brasileira', 'Estudo sobre Canudos.', '/img/livros/c50350e3df8c40d1a7edb2bfc36957f7.jpg', '2026-11-06 14:14:18.726713'),
(83, 'Macunaíma', 'Mário de Andrade', 'Literatura brasileira', 'Herói sem caráter representa o Brasil.', '/img/livros/f1ed2c9ee2984622b0ea763b4786c14f.jpg', '2026-11-06 14:14:42.441603'),
(84, 'Amar, Verbo Intransitivo', 'Mário de Andrade', 'Literatura brasileira', 'Educação sentimental da juventude burguesa.', '/img/livros/5510058a9bd04ff2b9c1adaaf81c6b5c.jpg', '2026-11-06 14:15:12.155146'),
(85, 'Alguma Poesia', 'Carlos Drummond de Andrade', 'Literatura brasileira', 'Poemas sobre cotidiano e introspecção.', '/img/livros/2a2088fdeaa541da8c4e178ffc38286c.jpg', '2026-11-06 14:15:36.005498'),
(86, 'Claro Enigma', 'Carlos Drummond de Andrade', 'Literatura brasileira', 'Poemas de reflexão existencial.', '/img/livros/80de1a4c0cda4f779048085e6fe75107.jpg', '2026-11-06 14:16:02.520177'),
(87, 'Morte e Vida Severina', 'João Cabral de Melo Neto', 'Literatura brasileira', 'Retirante enfrenta a dureza da vida.', '/img/livros/8d7495e4c2004583a3640c4e8e92d8bd.jpg', '2026-11-06 14:16:30.117869'),
(88, 'O Primo Basílio', 'Eça de Queirós', 'Literatura brasileira', 'Adultério e costumes burgueses.', '/img/livros/c35555a61f174a61a3ac8d852ac7b131.jpg', '2026-11-06 14:17:01.103733'),
(89, 'Olhos d\'água', 'onceição Evaristo', 'Literatura brasileira', 'Uma coletânea composta por 15 contos que abordam a realidade de pessoas negras marginalizadas no Brasil urbano.', '/img/livros/57dc813753344dbba9f42f7f79da9331.jpg', '2026-11-06 14:17:48.349567'),
(90, 'Negrinha', 'Monteiro Lobato', 'Literatura brasileira', 'Denúncia do preconceito e das injustiças.', '/img/livros/6914f72c110c4f21930d1b354b1f631d.jpg', '2026-11-06 14:18:13.772361'),
(91, 'Suicídas', 'Raphael Montes', 'Suspense', 'Um grupo de jovens é encontrado morto em um porão após participar de um jogo de roleta-russa. A investigação busca descobrir o que realmente aconteceu naquela noite.', '/img/livros/4c4c2bca31cc4cadbd40f9b2f0ae8ea3.jpg', '2026-11-17 13:39:56.466920'),
(92, 'Dias Perfeitos', 'Raphael Montes', 'Suspense', 'Téo, um estudante de medicina, desenvolve uma obsessão por Clarice. Quando ela rejeita seus sentimentos, ele toma uma atitude extrema e passa a tentar controlar a vida da jovem.', '/img/livros/661cfb679fb54a0f921ab799b21cf59c.jpg', '2026-11-17 13:40:52.126138'),
(93, 'Jantar Secreto', 'Raphael Montes', 'Suspense', 'Quatro amigos se mudam para o Rio de Janeiro e começam a organizar jantares exclusivos para pessoas ricas. Porém, o negócio esconde um segredo macabro que pode colocar suas vidas em risco.', '/img/livros/bd6f726eddc049b2aa3526891e7b51a7.jpg', '2026-11-17 13:41:56.402201'),
(94, 'Uma Mulher no Escuro', 'Raphael Montes', 'Suspense', 'Victoria sobrevive a um crime brutal durante a infância. Anos depois, já adulta, começa a ser assombrada novamente pelo passado, enquanto tenta descobrir em quem pode confiar.', '/img/livros/5d684f9f9eb544648e2bcb4547ddf54c.jpg', '2026-11-17 13:42:34.421999'),
(95, 'A Empregada', 'Freida McFadden', 'Suspense', 'Millie consegue emprego na casa de uma família rica, mas percebe que seus patrões escondem segredos perigosos. A situação começa a ficar cada vez mais assustadora.', '/img/livros/09118d5a04ce410aaf2d72447acd901c.jpg', '2026-11-17 13:44:15.076123'),
(96, 'O Silêncio dos Inocentes', 'Thomas Harris', 'Suspense', 'Uma jovem agente do FBI procura a ajuda de um perigoso assassino preso para capturar outro criminoso em série.', '/img/livros/64d6bdd6925c4140b183db8848276b6a.jpg', '2026-11-17 13:45:01.607595'),
(97, 'Garota Exemplar', 'Gillian Flynn', 'Suspense', 'No dia do aniversário de casamento, Amy desaparece misteriosamente. Seu marido passa a ser o principal suspeito, mas será que ele realmente é culpado?', '/img/livros/084a2405fda24bc69db711bee227a76d.jpg', '2026-11-17 13:46:00.701861'),
(98, 'É Assim Que Acaba', 'Colleen Hoover', 'Romance', 'Lily conhece Ryle, um neurocirurgião por quem se apaixona, mas o relacionamento começa a revelar situações difíceis que a fazem questionar suas escolhas.', '/img/livros/71791eac7b8445a98dec069854bfc656.jpg', '2026-11-17 13:47:02.691915'),
(99, 'O Acordo', 'Elle Kennedy', 'Romance', 'Hannah aceita ajudar Garrett a melhorar suas notas em troca de um favor. O acordo entre os dois acaba se transformando em algo inesperado.', '/img/livros/9737dbec55e54db5bacabda6107b6be8.jpg', '2026-11-17 13:47:43.277132'),
(100, 'Teto Para Dois', 'Beth O\'Leary', 'Romance', 'Tiffy e Leon dividem o mesmo apartamento, mas em horários diferentes. Mesmo sem se conhecerem pessoalmente, começam a desenvolver uma conexão por meio de bilhetes.', '/img/livros/9a56c437cd9e403898a6c1f7918942ba.jpg', '2026-11-17 13:48:21.669483'),
(101, 'A Biblioteca da Meia-Noite', 'Matt Haig', 'Ficção', 'Nora Seed encontra uma biblioteca misteriosa onde cada livro representa uma vida diferente que ela poderia ter vivido.', '/img/livros/e289e70cd70b4ad29e91fb4ed20c074e.webp', '2026-11-18 15:12:35.079523'),
(102, 'A Menina que Roubava Livros', 'Markus Zusak', 'Ficção', 'Durante a Segunda Guerra Mundial, uma menina encontra nos livros uma forma de enfrentar as dificuldades da vida na Alemanha nazista.', '/img/livros/14a5e265bdc94cf18e3dfa07440dc645.jpg', '2026-11-18 15:13:37.507260'),
(103, 'A Metamorfose', 'Franz Kafka', 'Drama', 'Gregor Samsa acorda transformado em uma criatura monstruosa e precisa lidar com as mudanças em sua relação com a família.', '/img/livros/a2e47140f56242c68ab1a94d6b4f2ff0.jpg', '2026-11-18 15:14:53.477121'),
(104, 'A Seleção', 'Kiera Cass', 'Romance', 'Em um reino dividido por castas, 35 jovens participam de uma competição para conquistar o coração do príncipe.', '/img/livros/889641e1bd974f879b63a582ddc70b08.jpg', '2026-11-18 15:15:22.123672'),
(105, 'As Crônicas de Nárnia', 'C. S. Lewis', 'Fantasia', 'Um grupo de crianças descobre um mundo mágico habitado por criaturas fantásticas e envolvido em grandes conflitos.', '/img/livros/5ef1bb8e44f04fbea3deeee8035cab25.jpg', '2026-11-18 15:16:00.600716'),
(106, 'As Vantagens de Ser Invisível', 'Stephen Chbosky', 'Drama', 'Por meio de cartas, um adolescente tímido relata suas experiências com amizade, amadurecimento e os desafios da juventude.', '/img/livros/ff463f3588274971abfeb991e85f03a9.webp', '2026-11-18 15:16:56.777199'),
(107, 'Extraordinário', 'R. J. Palacio', 'Drama', 'Auggie, um garoto que nasceu com uma condição facial rara, enfrenta o desafio de frequentar uma escola pela primeira vez.', '/img/livros/3d6de4697f4549df8aed0fc5372bb14e.jpg', '2026-11-18 15:17:30.968743'),
(108, 'O Pequeno Príncipe', 'Antoine de Saint-Exupéry', 'Fantasia', 'Um piloto conhece um pequeno príncipe vindo de outro planeta e aprende com ele sobre amizade, amor e os valores da vida.', '/img/livros/8064e4c814cf44978271da9a4a32684f.jpg', '2026-11-18 15:17:59.764288'),
(109, 'O Código Da Vinci', 'Dan Brown', 'Suspense', 'Após um assassinato no Museu do Louvre, um simbologista se envolve em uma investigação repleta de enigmas, códigos e segredos históricos.', '/img/livros/a8cecff21cf4482d9da095dc70248d9c.jpg', '2026-11-18 15:18:34.189345'),
(110, 'Quarto de Despejo', 'Carolina Maria de Jesus', 'Literatura brasileira', 'Em forma de diário, Carolina Maria de Jesus registra sua experiência como mulher negra, mãe e moradora de uma favela na cidade de São Paulo.', '/img/livros/02aca010214f443f9e7483ab9e4c7aa0.jpg', '2026-11-18 15:19:28.080839'),
(111, 'Torto Arado', 'Itamar Vieira Junior', 'Literatura brasileira', 'As irmãs Bibiana e Belonísia vivem em uma comunidade rural da Bahia, onde enfrentam desigualdades sociais e conflitos ligados à terra e à ancestralidade.', '/img/livros/fd16a3c517e449a9ad98d6e5f2b5962f.jpg', '2026-11-18 15:19:57.343677'),
(112, 'A Escrava Isaura', 'Bernardo Guimarães', 'Literatura brasileira', 'Isaura, uma jovem escravizada de origem branca, enfrenta as injustiças da escravidão e luta por liberdade.', '/img/livros/6832d0df87524732a10fae7c273a3fd5.jpg', '2026-11-18 15:20:31.120129'),
(113, 'A Revolução dos Bichos', 'George Orwell', 'Ficção', 'Os animais de uma fazenda se revoltam contra os humanos, mas acabam descobrindo como o poder pode gerar novas formas de opressão.', '/img/livros/e3699e042b014b138542ee34ae701ca2.jpg', '2026-11-18 15:21:07.147879'),
(114, 'O Sol é para Todos', 'Harper Lee', 'Drama', 'Pela perspectiva de uma menina, a história acompanha uma família no sul dos Estados Unidos e os conflitos sociais e raciais enfrentados por seu pai, um advogado.', '/img/livros/5810b70baeb54b9d89991ea98e4d7f8e.jpg', '2026-11-18 15:23:29.465986'),
(115, 'A Menina que Não Sabia Ler', 'John Harding', 'Drama', 'Em uma propriedade isolada, uma jovem órfã começa a descobrir segredos perturbadores sobre sua família e o lugar onde vive.', '/img/livros/b9febfc48f764854930d068c4c0c06ff.jpg', '2026-11-18 15:24:06.944000'),
(116, 'A Vida de Pi', 'Yann Martel', 'Drama', 'Após um naufrágio, um jovem indiano fica à deriva no oceano em um barco salva-vidas, acompanhado por um tigre-de-bengala.', '/img/livros/c17fbd125af547b08ace0d416772e1fc.jpg', '2026-11-18 15:24:43.749867'),
(117, 'O Menino do Pijama Listrado', 'John Boyne', 'Drama', 'Durante a Segunda Guerra Mundial, Bruno, filho de um oficial alemão, conhece um garoto que vive do outro lado de uma cerca e desenvolve com ele uma amizade improvável.', '/img/livros/5e4146868d8a4db1abbc05b7c2f4eaf6.jpg', '2026-11-18 15:25:16.276294'),
(118, 'A Cor Púrpura', 'Alice Walker', 'Drama', 'Celie, uma mulher negra no sul dos Estados Unidos, enfrenta uma vida marcada por injustiças e dificuldades enquanto descobre sua própria força e independência.', '/img/livros/4092fa7165fe42c29e2365b7e6b80584.jpg', '2026-11-18 15:25:46.367691'),
(119, 'O Caçador de Pipas', 'Khaled Hosseini', 'Drama', 'Amir relembra sua infância no Afeganistão e a amizade com Hassan, marcada por um acontecimento que mudaria suas vidas. Anos depois, ele retorna ao país em busca de redenção.', '/img/livros/b805173056614759946fd0784a4ba4d3.jpg', '2026-11-18 15:26:11.082975'),
(120, 'Reparação', 'Ian McEwan', 'Drama', 'Uma jovem escritora comete um erro que transforma profundamente a vida de duas pessoas, acompanhando as consequências de suas escolhas ao longo dos anos.', '/img/livros/7879b350003e431b9c8a5197ae5b7472.jpg', '2026-11-18 15:27:16.378897');

-- --------------------------------------------------------

--
-- Estrutura para tabela `reviews`
--

CREATE TABLE `reviews` (
  `Id` int(11) NOT NULL,
  `UsuarioId` varchar(255) NOT NULL,
  `LivroId` int(11) NOT NULL,
  `Comentario` varchar(2000) NOT NULL,
  `Nota` int(11) NOT NULL,
  `DataCriacao` datetime(6) NOT NULL,
  `DataAtualizacao` datetime(6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `reviews`
--

INSERT INTO `reviews` (`Id`, `UsuarioId`, `LivroId`, `Comentario`, `Nota`, `DataCriacao`, `DataAtualizacao`) VALUES
(2, '40c3d855-6673-4337-8e6c-93c204c3dc5b', 75, 'Livro muito completo e recheado de elementos característicos da sociedade brasileira, correlacionando diversos estilos da literatura tornado a obra de fácil entendimento mas com profundidade exemplar... Realmente excepcional!', 4, '2026-11-17 13:53:23.552523', NULL),
(4, '8fd4f688-49cb-4d4e-94de-4c1522047764', 76, 'Um livro emocionante, reflexivo e cheio de significado. A história de Macabéa desperta empatia e revela, de maneira sensível, a realidade de quem vive à margem da sociedade. Uma obra que permanece na memória.', 5, '2026-11-18 17:37:18.161002', NULL),
(5, '0e8e1ca1-61f0-4170-b8f2-35295c667c1e', 108, 'Uma leitura emocionante e cheia de ensinamentos sobre a vida. O Pequeno Príncipe mostra que as coisas mais importantes não podem ser vistas apenas com os olhos, mas compreendidas pelo coração.', 5, '2026-11-18 17:47:30.249683', NULL);

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`);

--
-- Índices de tabela `aspnetroles`
--
ALTER TABLE `aspnetroles`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `RoleNameIndex` (`NormalizedName`);

--
-- Índices de tabela `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetUserClaims_UserId` (`UserId`);

--
-- Índices de tabela `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  ADD KEY `IX_AspNetUserLogins_UserId` (`UserId`);

--
-- Índices de tabela `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD PRIMARY KEY (`UserId`,`RoleId`),
  ADD KEY `IX_AspNetUserRoles_RoleId` (`RoleId`);

--
-- Índices de tabela `aspnetusers`
--
ALTER TABLE `aspnetusers`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  ADD KEY `EmailIndex` (`NormalizedEmail`);

--
-- Índices de tabela `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD PRIMARY KEY (`UserId`,`LoginProvider`,`Name`);

--
-- Índices de tabela `autoresdestaque`
--
ALTER TABLE `autoresdestaque`
  ADD PRIMARY KEY (`Id`);

--
-- Índices de tabela `banners`
--
ALTER TABLE `banners`
  ADD PRIMARY KEY (`Id`);

--
-- Índices de tabela `destaquesmes`
--
ALTER TABLE `destaquesmes`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `IX_DestaquesMes_Ano_Mes` (`Ano`,`Mes`),
  ADD KEY `IX_DestaquesMes_LivroId` (`LivroId`);

--
-- Índices de tabela `favoritos`
--
ALTER TABLE `favoritos`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `IX_Favoritos_UsuarioId_LivroId` (`UsuarioId`,`LivroId`),
  ADD KEY `IX_Favoritos_LivroId` (`LivroId`);

--
-- Índices de tabela `livros`
--
ALTER TABLE `livros`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Livros_Genero` (`Genero`),
  ADD KEY `IX_Livros_Titulo` (`Titulo`);

--
-- Índices de tabela `reviews`
--
ALTER TABLE `reviews`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `IX_Reviews_UsuarioId_LivroId` (`UsuarioId`,`LivroId`),
  ADD KEY `IX_Reviews_DataCriacao` (`DataCriacao`),
  ADD KEY `IX_Reviews_LivroId` (`LivroId`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de tabela `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de tabela `autoresdestaque`
--
ALTER TABLE `autoresdestaque`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT de tabela `banners`
--
ALTER TABLE `banners`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT de tabela `destaquesmes`
--
ALTER TABLE `destaquesmes`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT de tabela `favoritos`
--
ALTER TABLE `favoritos`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT de tabela `livros`
--
ALTER TABLE `livros`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=121;

--
-- AUTO_INCREMENT de tabela `reviews`
--
ALTER TABLE `reviews`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Restrições para tabelas despejadas
--

--
-- Restrições para tabelas `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `destaquesmes`
--
ALTER TABLE `destaquesmes`
  ADD CONSTRAINT `FK_DestaquesMes_Livros_LivroId` FOREIGN KEY (`LivroId`) REFERENCES `livros` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `favoritos`
--
ALTER TABLE `favoritos`
  ADD CONSTRAINT `FK_Favoritos_AspNetUsers_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_Favoritos_Livros_LivroId` FOREIGN KEY (`LivroId`) REFERENCES `livros` (`Id`) ON DELETE CASCADE;

--
-- Restrições para tabelas `reviews`
--
ALTER TABLE `reviews`
  ADD CONSTRAINT `FK_Reviews_AspNetUsers_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_Reviews_Livros_LivroId` FOREIGN KEY (`LivroId`) REFERENCES `livros` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
