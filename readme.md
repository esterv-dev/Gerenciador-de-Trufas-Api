Este projeto consiste no desenvolvimento de uma API REST para o gerenciamento de uma loja de trufas, permitindo o cadastro de usuários, autenticação com JWT, gerenciamento de produtos (trufas), controle de pedidos, carrinho de compras, estoque e acompanhamento de pagamentos. A API foi desenvolvida em ASP.NET Core utilizando Entity Framework Core e SQL Server como banco de dados.

Para a modelagem do banco de dados utilizamos quatro entidades principais: Usuario, Trufa, Pedido e PedidoItem. O relacionamento entre Usuário e Pedido é do tipo 1:N, onde um usuário pode possuir vários pedidos, mas cada pedido pertence a apenas um usuário. Também implementamos um relacionamento N:N entre Pedidos e Trufas, utilizando a entidade intermediária PedidoItem, permitindo que um pedido contenha várias trufas e que uma mesma trufa possa fazer parte de diversos pedidos.

Toda a estrutura do banco foi criada utilizando Entity Framework Core Migrations, através dos comandos dotnet ef migrations add e dotnet ef database update. Além disso, utilizamos um Data Seeder, implementado com o DbInitializer, responsável por criar automaticamente os perfis Administrador e Cliente, além do usuário administrador e das trufas iniciais para facilitar os testes da aplicação.

As controllers foram responsáveis por implementar toda a comunicação entre o cliente e o banco de dados. O AuthController realiza o cadastro, login, geração de token JWT e consulta de usuários. O TrufasController implementa o CRUD completo das trufas, permitindo listar, buscar por ID, cadastrar, atualizar, alterar estoque e realizar remoção lógica. O PedidosController gerencia o carrinho de compras, criação e finalização de pedidos, atualização de status, controle de pagamentos, consulta de dívidas, dashboard administrativo e relatórios dos clientes que mais compraram.

Durante o desenvolvimento seguimos as boas práticas exigidas para APIs REST. Todas as operações utilizam métodos assíncronos do Entity Framework Core, como ToListAsync(), FirstOrDefaultAsync() e SaveChangesAsync(), utilizando async e await para melhorar o desempenho da aplicação. Também utilizamos AsNoTracking() e projeção com Select() nas consultas de leitura para otimizar a performance.

Para garantir maior segurança e organização da aplicação, utilizamos DTOs (Data Transfer Objects), evitando retornar diretamente as entidades do Entity Framework. Foram criados DTOs de entrada (Request) e saída (Response) para autenticação, trufas e pedidos. Todos os dados recebidos são validados através das Data Annotations, utilizando atributos como [Required], [StringLength], [Range], [EmailAddress], [Url] e [EnumDataType], garantindo que apenas informações válidas sejam processadas pela API.

A autenticação foi implementada utilizando ASP.NET Identity juntamente com JWT (JSON Web Token). O TokenService é responsável por gerar o token contendo informações do usuário e seus perfis de acesso, permitindo controlar permissões através de autenticação e autorização baseada em roles (Administrador e Cliente).

Os principais códigos de resposta HTTP também foram utilizados corretamente durante o desenvolvimento, como 200 (OK) para consultas realizadas com sucesso, 201 (Created) para criação de registros, 204 (No Content) para atualizações e exclusões, 400 (Bad Request) para erros de validação e 404 (Not Found) quando um recurso não é localizado.

Para executar o projeto é necessário configurar a string de conexão do SQL Server e as configurações do JWT no arquivo de configuração (ou User Secrets). Em seguida, executar as migrations com:

dotnet ef database update

Depois basta iniciar a aplicação com:

dotnet run

A documentação e os testes dos endpoints podem ser realizados através do Swagger, disponível automaticamente ao iniciar a API em ambiente de desenvolvimento.