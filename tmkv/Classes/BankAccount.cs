using Tumakov.Enums;

namespace Tumakov.Classes
{
    public class BankAccount
    {
        private int accountNumber;        
        private double balance;           
        private AccountType accountType;  

        private static int nextNumber = 1000; // Счетчик для номеров счетов

        // Конструктор - создает новый счет
        public BankAccount(double startBalance, AccountType type)
        {
            accountNumber = nextNumber;
            nextNumber = nextNumber + 1;
            balance = startBalance;
            accountType = type;
        }

        // Получить номер счета
        public int GetAccountNumber()
        {
            return accountNumber;
        }

        // Получить баланс
        public double GetBalance()
        {
            return balance;
        }

        // Получить тип счета
        public AccountType GetAccountType()
        {
            return accountType;
        }

        // Пополнить счет
        public void Deposit(double amount)
        {
            balance = balance + amount;
        }

        // Снять деньги со счета
        public void Withdraw(double amount)
        {
            balance = balance - amount;
        }

        // Упражнение 8.1 - Перевод денег с одного счета на другой
        // fromAccount - счет откуда снимаем, amount - сумма перевода
        public bool Transfer(BankAccount fromAccount, double amount)
        {
            // Проверяем, есть ли достаточно денег на счете
            if (fromAccount.GetBalance() >= amount && amount > 0)
            {
                fromAccount.Withdraw(amount);  // Снимаем деньги со счета-источника
                this.Deposit(amount);          // Зачисляем на текущий счет
                return true;  // Перевод успешен
            }
            return false;  // Недостаточно средств
        }

        // Вывести информацию о счете
        public void PrintInfo()
        {
            Console.WriteLine("Счёт: " + accountNumber);
            Console.WriteLine("Тип: " + accountType);
            Console.WriteLine("Баланс: " + balance + " руб.");
        }
    }
}