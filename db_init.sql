-- PostgreSQL database dump cleaned for Docker initialization
-- Tables creation

CREATE TABLE IF NOT EXISTS public."Authors" (
    "Id" integer NOT NULL,
    "Name" character varying(150) NOT NULL,
    "Bio" text,
    "CreatedAt" timestamp with time zone
);

CREATE SEQUENCE IF NOT EXISTS public."Authors_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

ALTER TABLE public."Authors" ALTER COLUMN "Id" SET DEFAULT nextval('public."Authors_Id_seq"'::regclass);

CREATE TABLE IF NOT EXISTS public."Genres" (
    "Id" integer NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Description" text,
    "CreatedAt" timestamp with time zone
);

CREATE SEQUENCE IF NOT EXISTS public."Genres_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

ALTER TABLE public."Genres" ALTER COLUMN "Id" SET DEFAULT nextval('public."Genres_Id_seq"'::regclass);

CREATE TABLE IF NOT EXISTS public."Books" (
    "Id" integer NOT NULL,
    "Title" character varying(200) NOT NULL,
    "Synopsis" text,
    "PublishDate" timestamp with time zone,
    "AuthorId" integer NOT NULL,
    "GenreId" integer NOT NULL,
    "CreatedAt" timestamp with time zone
);

CREATE SEQUENCE IF NOT EXISTS public."Books_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

ALTER TABLE public."Books" ALTER COLUMN "Id" SET DEFAULT nextval('public."Books_Id_seq"'::regclass);

CREATE TABLE IF NOT EXISTS public."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL
);

-- Add constraints
ALTER TABLE ONLY public."Authors"
    ADD CONSTRAINT "PK_Authors" PRIMARY KEY ("Id");

ALTER TABLE ONLY public."Genres"
    ADD CONSTRAINT "PK_Genres" PRIMARY KEY ("Id");

ALTER TABLE ONLY public."Books"
    ADD CONSTRAINT "PK_Books" PRIMARY KEY ("Id");

ALTER TABLE ONLY public."__EFMigrationsHistory"
    ADD CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId");

-- Create indexes
CREATE INDEX IF NOT EXISTS "IX_Books_AuthorId" ON public."Books" USING btree ("AuthorId");
CREATE INDEX IF NOT EXISTS "IX_Books_GenreId" ON public."Books" USING btree ("GenreId");

-- Add foreign keys
ALTER TABLE ONLY public."Books"
    ADD CONSTRAINT "FK_Books_Authors_AuthorId" FOREIGN KEY ("AuthorId") REFERENCES public."Authors"("Id") ON DELETE CASCADE;

ALTER TABLE ONLY public."Books"
    ADD CONSTRAINT "FK_Books_Genres_GenreId" FOREIGN KEY ("GenreId") REFERENCES public."Genres"("Id") ON DELETE CASCADE;

-- Insert data
INSERT INTO public."Authors" ("Id", "Name", "Bio", "CreatedAt") VALUES
(5, 'Martin Fowler', NULL, '2025-12-04 00:35:44.25-03'),
(6, 'Isaac Asimov', NULL, '2025-12-04 00:35:44.25097-03'),
(7, 'Donatelo', NULL, '2025-12-04 00:35:44.25097-03'),
(8, 'Jane Austen', NULL, '2025-12-04 00:35:44.25097-03'),
(9, 'Raphael', 'teste de biografia adicionada', '2025-12-04 00:35:44.25097-03'),
(12, 'J.R.R. Tolkien', 'essa é a biografia desse autor', '2025-12-04 00:36:17.746057-03'),
(14, 'Yuval Noah Harari', NULL, '2025-12-04 00:36:17.746057-03'),
(15, 'Lutero', NULL, '2025-12-04 00:36:17.746057-03'),
(16, 'Korea Chan', 'koreano baiano que nao joga nada', '2025-12-04 23:22:33.909398-03')
ON CONFLICT DO NOTHING;

INSERT INTO public."Genres" ("Id", "Name", "Description", "CreatedAt") VALUES
(1, 'Ficção Científica', 'teste de descrição', '2025-12-04 00:35:37.816497-03'),
(2, 'Fantasia', NULL, '2025-12-04 00:35:37.816497-03'),
(3, 'Romance', NULL, '2025-12-04 00:35:37.816497-03'),
(4, 'História', NULL, '2025-12-04 00:35:37.816497-03'),
(5, 'Tecnologia', NULL, '2025-12-04 00:35:37.816497-03'),
(6, 'Anime', 'Desenho japones', '2025-12-04 23:34:46.046017-03')
ON CONFLICT DO NOTHING;

INSERT INTO public."Books" ("Id", "Title", "Synopsis", "PublishDate", "AuthorId", "GenreId", "CreatedAt") VALUES
(16, 'Fundação', 'adicionando sinopse', NULL, 5, 1, '2025-12-04 00:38:05.341771-03'),
(17, 'O Senhor dos Anéis', NULL, NULL, 6, 2, '2025-12-04 00:38:05.341771-03'),
(18, 'Orgulho e Preconceito', NULL, NULL, 7, 3, '2025-12-04 00:38:05.341771-03'),
(19, 'Sapiens: Uma Breve História da Humanidade', NULL, NULL, 8, 4, '2025-12-04 00:38:05.341771-03'),
(20, 'Refactoring: Improving the Design of Existing Code', NULL, NULL, 9, 5, '2025-12-04 00:38:05.341771-03'),
(55, 'Fundação Estelar', 'A humanidade expande-se para além da galáxia sob uma nova ordem científica.', NULL, 5, 1, '2025-12-04 00:35:37.816-03'),
(56, 'A Cidade e as Estrelas', 'Uma utopia futurista confronta seu passado esquecido.', NULL, 5, 1, '2025-12-04 00:35:37.816-03'),
(57, 'Robôs e Impérios', 'A evolução das leis da robótica em um novo cenário político interestelar.', NULL, 5, 1, '2025-12-04 00:35:37.816-03'),
(58, 'Dragões do Espaço', 'Criaturas míticas ressurgem em colônias humanas distantes.', NULL, 5, 1, '2025-12-04 00:35:37.816-03'),
(59, 'O Senhor dos Autômatos', 'Artefatos conscientes mudam o destino da Terra-média tecnológica.', NULL, 6, 2, '2025-12-04 00:35:37.816-03'),
(60, 'As Crônicas de Eldor', 'Um artefato antigo escolhe um portador improvável para salvar reinos em guerra.', NULL, 6, 2, '2025-12-04 00:35:37.816-03'),
(61, 'O Anel da Verdade', 'Uma relíquia revela segredos ancestrais de um reino esquecido.', NULL, 6, 2, '2025-12-04 00:35:37.816-03'),
(62, 'Caminhos de Valinor', 'Uma peregrinação mítica em busca de redenção e memória.', NULL, 6, 2, '2025-12-04 00:35:37.816-03'),
(63, 'Orgulho e Circuitos', 'Uma engenheira enfrenta dilemas éticos em um mundo dominado por IA.', NULL, 7, 5, '2025-12-04 00:35:37.816-03'),
(64, 'Razão e Algoritmos', 'A sociedade vitoriana repensada com máquinas lógicas e paixões humanas.', NULL, 7, 5, '2025-12-04 00:35:37.816-03'),
(65, 'O Romance dos Dados', 'Dois analistas se apaixonam enquanto decifram padrões misteriosos.', NULL, 7, 5, '2025-12-04 00:35:37.816-03'),
(66, 'Cartas de um Sistema', 'Correspondências revelam um amor impossível entre mundos diferentes.', NULL, 7, 3, '2025-12-04 00:35:37.816-03'),
(67, 'Refatorando o Futuro', 'A evolução de código limpo em ambientes ágeis e complexos.', NULL, 15, 5, '2025-12-04 00:35:37.816-03'),
(68, 'O Código do Caos', 'Padrões ocultos em sistemas de software que desafiam a ordem.', NULL, 15, 5, '2025-12-04 00:35:37.816-03'),
(69, 'Arquitetura das Ideias', 'Como organizações e software se influenciam mutuamente.', NULL, 15, 5, '2025-12-04 00:35:37.816-03'),
(70, 'A Última Refatoração', 'Um veterano revisita seu legado em busca de excelência técnica.', NULL, 15, 5, '2025-12-04 00:35:37.816-03'),
(71, 'Sapiens e os Dragões', 'Uma releitura fantástica da história humana com criaturas míticas.', NULL, 14, 2, '2025-12-04 00:35:37.816-03'),
(72, 'Sapiens: A História dos Humanos', 'Uma análise da trajetória humana e seus pontos de inflexão.', NULL, 14, 4, '2025-12-04 00:35:37.816-03'),
(73, 'Homo Deus: Visões Tecnológicas', 'Futuros possíveis guiados por dados, IA e ambição humana.', NULL, 14, 5, '2025-12-04 00:35:37.816-03'),
(74, 'Civilizações Invisíveis', 'Ecos de sociedades esquecidas e seus legados.', NULL, 14, 4, '2025-12-04 00:35:37.816-03'),
(75, 'Tecnologia dos Magos', 'Magia e ciência colidem em um mundo dividido.', NULL, 6, 2, '2025-12-04 00:35:37.816-03'),
(76, 'História dos Reinos Ocultos', 'Uma arqueóloga descobre civilizações mágicas perdidas.', NULL, 14, 4, '2025-12-04 00:35:37.816-03'),
(77, 'Romance Intergaláctico', 'Amor entre espécies em uma estação espacial isolada.', NULL, 7, 1, '2025-12-04 00:35:37.816-03'),
(78, 'Fundação e Magia', 'Uma fusão entre ciência e encantamentos para salvar a galáxia.', NULL, 5, 2, '2025-12-04 00:35:37.816-03'),
(79, 'História das Estrelas', 'A origem dos povos galácticos contada por seus descendentes.', NULL, 14, 1, '2025-12-04 00:35:37.816-03'),
(80, 'Tecnologia dos Sentimentos', 'Dispositivos capturam emoções humanas e as transformam em arte.', NULL, 15, 5, '2025-12-04 00:35:37.816-03'),
(81, 'Código e Preconceito', 'Uma jovem programadora desafia normas sociais numa corporação elitista.', NULL, 7, 5, '2025-12-04 00:35:37.816-03'),
(82, 'O Senhor dos Códigos', 'Um mago digital protege o último repositório sagrado.', NULL, 6, 5, '2025-12-04 00:35:37.816-03'),
(83, 'Fundação do Amor', 'Uma cientista descobre que o amor pode ser calculado.', NULL, 5, 3, '2025-12-04 00:35:37.816-03'),
(84, 'Romance dos Robôs', 'Máquinas desenvolvem sentimentos em um laboratório secreto.', NULL, 5, 1, '2025-12-04 00:35:37.816-03'),
(85, 'História dos Amantes Perdidos', 'Cartas revelam um romance esquecido entre dois historiadores.', NULL, 14, 3, '2025-12-04 00:35:37.816-03'),
(86, 'Tecnologia dos Sonhos', 'Dispositivos permitem viver histórias enquanto dorme.', NULL, 15, 5, '2025-12-04 00:35:37.816-03'),
(87, 'O Romance da Fundação', 'Uma jovem se apaixona por um cientista revolucionário.', NULL, 7, 1, '2025-12-04 00:35:37.816-03'),
(88, 'Dragões e Dados', 'Um RPG onde os dados revelam o destino real dos jogadores.', NULL, 6, 5, '2025-12-04 00:35:37.816-03'),
(89, 'Crônicas de Baianópolis', 'Um cronista coreano-baiano narra a história de uma cidade improvável.', NULL, 16, 4, '2025-12-04 00:35:37.816-03')
ON CONFLICT DO NOTHING;

INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") VALUES
('20251204031437_InitialCreate', '10.0.0')
ON CONFLICT DO NOTHING;

-- Update sequences
SELECT pg_catalog.setval('public."Authors_Id_seq"', 16, true);
SELECT pg_catalog.setval('public."Books_Id_seq"', 89, true);
SELECT pg_catalog.setval('public."Genres_Id_seq"', 6, true);
