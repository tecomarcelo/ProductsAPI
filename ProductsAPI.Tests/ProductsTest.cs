using Bogus;
using FluentAssertions;
using ProductsAPI.Application.Models.Commands;
using ProductsAPI.Application.Models.Queries;
using ProductsAPI.Tests.Helpers;
using System.Net;

namespace ProductsAPI.Tests
{
    public class ProductsTest
    {
        //atributos
        private readonly string? _endpoint;
        private readonly Faker? _faker;

        //construtor
        public ProductsTest()
        {
            _endpoint = "/api/products";
            _faker = new Faker("pt_BR");
        }

        [Fact]
        public async Task <ProductsDTO> Test_Products_Post_Returns_Created()
        {
            //Definindo os dados da requisição (cadastro)
            var command = new ProductsCreateCommand
            {
                Name = _faker?.Commerce.ProductName(),
                Price = decimal.Parse(_faker?.Commerce.Price(2)),
                Quantity = _faker.Random.Number(1, 100)
            };

            //Criando um objeto HTTP CLIENT para executar chamadas para a API
            var client = TestHelper.CreateClient;

            //executando a chamada para o serviço da API, enviando o commmand e capturando a resposta
            var result = await client.PostAsync(_endpoint, TestHelper.CreateContent(command));

            //verificando se a resposta é 201 (Created)
            result.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

            //deserializando os dados retornados pela API
            return TestHelper.ReadResponse<ProductsDTO>(result);
        }

        [Fact]
        public async Task Test_Products_Put_Returns_Ok()
        {
            //executando o teste para cadatro de produto
            var dto = await Test_Products_Post_Returns_Created();

            //Definindo os dados da requisição (update)
            var command = new ProductsUpdateCommand
            {
                Id = dto.Id, //enviando o id do produto cadastrado
                Name = _faker?.Commerce.ProductName(),
                Price = decimal.Parse(_faker?.Commerce.Price(2)),
                Quantity = _faker.Random.Number(1, 100)
            };

            //Criando um objeto HTTP CLIENT para executar chamadas para API
            var client = TestHelper.CreateClient;

            //executando a chamada para o serviço da API, enviando o command e capturando a resposta
            var result = await client.PutAsync(_endpoint, TestHelper.CreateContent(command));

            //verificando se a resposta é 200(OK)
            result.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Test_Products_Delete_Returns_Ok()
        {
            //executando o teste para cadatro de produto
            var dto = await Test_Products_Post_Returns_Created();

            //Criando um objeto HTTP CLIENT para executar chamadas para API
            var client = TestHelper.CreateClient;

            //executando a chamada para o serviço da API, enviando o id e capturando a resposta
            var result = await client.DeleteAsync($"{_endpoint}/{dto.Id}");

            // Deserializando e verificando se o Id deletado é o mesmo do produto criado
            var resultDto = TestHelper.ReadResponse<ProductsDTO>(result);
            resultDto.Id.Should().Be(dto.Id);

            //verificando se a resposta é 200 (OK)
            result.StatusCode.Should().Be(HttpStatusCode.OK);

            //verificando pelo id se o produto foi apagado
            var check = await client.GetAsync($"{_endpoint}");
            var listCheckDto = TestHelper.ReadResponse<List<ProductsDTO>>(check);
            listCheckDto.FirstOrDefault(p => p.Id.Equals(dto.Id)).Should().BeNull();
        }

        [Fact]
        public async Task Test_Products_GetAll_Returns_Ok()
        {
            //executando o teste para cadatro de produto
            var dto = await Test_Products_Post_Returns_Created();

            //Criando um objeto HTTP CLIENT para executar chamadas para API
            var client = TestHelper.CreateClient;

            //executando a chamada para o serviço da API e capturando a resposta
            var result = await client.GetAsync(_endpoint);

            //verificando se a resposta é 200 (OK)
            result.StatusCode.Should().Be(HttpStatusCode.OK);

            // Deserializando e verificando se o Id deletado existe
            var list = TestHelper.ReadResponse<List<ProductsDTO>>(result);
            list.FirstOrDefault(p => p.Id.Equals(dto.Id)).Should().NotBeNull();
        }

        [Fact]
        public async Task Test_Products_GetById_Returns_Ok()
        {
            //executando o teste para cadatro de produto
            var dto = await Test_Products_Post_Returns_Created();

            //Criando um objeto HTTP CLIENT para executar chamadas para API
            var client = TestHelper.CreateClient;

            //executando a chamada para o serviço da API, enviando o id e capturando a resposta
            var result = await client.GetAsync($"{_endpoint}/{dto.Id}");

            //verificando se a resposta é 200 (OK)
            result.StatusCode.Should().Be(HttpStatusCode.OK);

            // Deserializando e verificando se é o mesmo produto criado
            var resultDto = TestHelper.ReadResponse<ProductsDTO>(result);
            resultDto.Id.Should().Be(dto.Id);
            resultDto.Name.Should().Be(dto.Name);
        }
    }
}
