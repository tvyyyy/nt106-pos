namespace BobaShop.Application.Common.Constants;

public static class ApiRoutes
{
    public const string Chat = "/api/chat";

    public static class Auth
    {
        public const string Base = "/api/auth";
        public const string Register = "register";
        public const string Login = "login";
        public const string Me = "me";
    }

    public static class Categories
    {
        public const string Base = "/api/categories";
    }

    public static class Products
    {
        public const string Base = "/api/products";
        public const string ById = "{id:int}";
    }

    public static class Toppings
    {
        public const string Base = "/api/toppings";
    }

    public static class Tables
    {
        public const string Base = "/api/tables";
    }

    public static class Orders
    {
        public const string Base = "/api/orders";
        public const string ById = "{id:int}";
        public const string Cancel = "{id:int}/cancel";
    }

    public static class Recommendations
    {
        public const string Base = "/api/recommendations";
        public const string Popular = "/popular";
        public const string TopRated = "/top-rated";
        public const string New = "/new";
        public const string ForYou = "/for-you";
    }

    public static class Hubs
    {
        public const string Orders = "/hubs/orders";
        public const string Notifications = "/hubs/notifications";
    }

    public static class Manager
    {
        public const string Products = "/api/manager/products";
        public const string Toppings = "/api/manager/toppings";
        public const string Tables = "/api/manager/tables";
        public const string Revenue = "/api/manager/reports/revenue";

        public static class Orders
        {
            public const string Base = "/api/manager/orders";
            public const string ById = "{id:int}";
            public const string Status = "{id:int}/status";
        }
    }
}
