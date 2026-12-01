using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using ServiceSenter.Views;
using ServiceSenter.Models;
using ServiceSenter.Patterns.State; 
namespace ServiceSenter.Tests
{
    public class AppTests
    {
        /// <summary>
        /// тест 1 - проверка хеширования пароля
        /// </summary> 
        [Fact]
        public void HashPassword_ShouldReturnCorrectHash()
        {
            string password = "admin123";
            string expectedHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9";

            string actualHash = LoginWindow.HashPassword(password);

            Assert.Equal(expectedHash, actualHash);
        }

        /// <summary>
        /// тест 2 - проверка работы паттерна состояния - из состояния выдана нельзя в состояние вработе
        /// </summary>
        [Fact]
        public void StatePattern_IssuedToInProgress_ShouldReturnFalse()
        {
            var context = new RequestStateContext(RequestStatusEnum.Выдана);

            bool canTransition = context.CanTransitionTo(RequestStatusEnum.ВРаботе);

            //должно быть false
            Assert.False(canTransition); 
        }

        /// <summary>
        /// тест 3 - проверка работы паттерна состояние - можно перевести состояние из принята в состояние вработе
        /// </summary>
        [Fact]
        public void StatePattern_AcceptedToInProgress_ShouldReturnTrue()
        {
            var context = new RequestStateContext(RequestStatusEnum.Принята);

            bool canTransition = context.CanTransitionTo(RequestStatusEnum.ВРаботе);

            //должно быть true
            Assert.True(canTransition); 
        }

        /// <summary>
        /// тест 4 - проверка работы паттерна фабрика - для роли администратор открывается верное окно
        /// </summary>
        [Fact]
        public void Factory_ShouldReturnAdminFactory_ForAdminRole()
        {
            string role = "Администратор";

            var factory = ServiceSenter.Patterns.Factory.WindowFactoryProvider.GetFactory(role);

            Assert.NotNull(factory);
            Assert.IsType<ServiceSenter.Patterns.Factory.AdminWindowFactory>(factory);
        }

        /// <summary>
        /// тест 5 - проверка логики поиска по номеру заявки
        /// </summary>
        [Fact]
        public void SearchLogic_ById_ShouldFindPartialMatch()
        {
            int requestIdInDatabase = 125;
            string userSearchInput = "12"; 

            bool isMatch = requestIdInDatabase.ToString().Contains(userSearchInput);

            Assert.True(isMatch);
        }

        /// <summary>
        /// тест 6 - проверка на сохранение фио клиента
        /// </summary>
        [Fact]
        public void ClientModel_ShouldStoreFullName()
        {
            var client = new Client();

            client.FullName = "Петров Петр";

            Assert.Equal("Петров Петр", client.FullName);
        }

        /// <summary>
        /// тест 7 - проверка валидации пустых полей
        /// </summary>
        [Fact]
        public void Validation_EmptyField_ShouldBeInvalid()
        {
            string emptyText = "   "; 

            bool isValid = !string.IsNullOrWhiteSpace(emptyText);

            //должно быть false (поле невалидно)
            Assert.False(isValid);
        }
    }
}