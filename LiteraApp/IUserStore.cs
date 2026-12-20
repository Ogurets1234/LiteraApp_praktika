using System;

namespace LiteraApp
{
    // Операции с хранилищем, которые нужны правилам авторизации.
    // Интерфейс позволяет проверять правила без базы данных.
    public interface IUserStore
    {
        User GetByLogin(string login);
        void RegisterFail(int userId, bool block);   // +1 к счётчику, при block - блокировка
        void Block(int userId);
        void RegisterSuccess(int userId, DateTime now);
    }
}
