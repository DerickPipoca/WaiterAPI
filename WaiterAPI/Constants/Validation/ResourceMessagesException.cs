namespace WaiterAPI.Constants.Validation
{
    public static class ResourceMessagesException
    {
        public static readonly string NAME_EMPTY = "O nome não pode ser vazio.";
        public static readonly string NAME_LENGTH = "O tamanho do nome é inválido.";
        public static readonly string USERNAME_ALREADY_USED = "Já existe um usuário com este nome.";
        public static readonly string WAITER_ALREADY_OWN = "Já existe um usuário com este garçom.";
        public static readonly string WAITER_DOESNT_EXIST = "Este garçom não existe ou está desativado.";
        public static readonly string TABLE_DOESNT_EXIST = "Esta mesa não existe ou está desativada.";
        public static readonly string ROLE_EMPTY = "O cargo não pode ser vazio.";
        public static readonly string ROLE_LENGTH = "O tamanho do cargo é inválido.";
        public static readonly string PASSWORD_EMPTY = "A senha não pode ser vazia.";
        public static readonly string PASSWORD_LENGTH_6_TO_25 = "O tamanho da senha é inválido. Ela deve ter de 6 caractéres a 25.";
        public static readonly string WRONG_PASSWORD_OR_USERNAME = "Sua senha ou nome estão errados.";
        public static readonly string LONG_DESCRIPTION = "A descrição é muito longa";
        public static readonly string CLIENT_NOT_FOUND = "O usuário não foi encontrado.";
        public static readonly string PRICE_EMPTY = "O preço está inválido.";
        public static readonly string PRICE_GREATER_THAN_0 = "O preço deve ser acima de 0.";
        public static readonly string TABLE_NUMBER_EMPTY = "O número da mesa está inválido.";
        public static readonly string TABLE_GUEST_MAX_INVALID = "O número de clientes maximo está inválido.";
        public static readonly string TABLE_GUEST_MAX_GREATER_THAN_0 = "O número de clientes maximo deve ser maior que 0.";
        public static readonly string SALARY_INVALID = "O salário é inválido.";
        public static readonly string PHONE_EMPTY = "O número de telefone está vazio.";
        public static readonly string PHONE_LENGTH = "O número de telefone possui um tamanho inválido.";
        public static readonly string NULL_TABLE_ID = "A mesa não pode ser nula.";
        public static readonly string NULL_WAITER_ID = "O garçom não pode ser nulo.";
        public static readonly string NULL_DISH_ID = "O prato não pode ser nulo.";
        public static readonly string EMPTY_DISHES = "Os pedidos não podem ser vazios.";
        public static readonly string ONE_OR_MORE_DISHES_NULL = "Um ou mais pratos fornecidos não existem.";
        public static readonly string ONE_OR_MORE_DISHES_EMPTY = "Um ou mais pratos fornecidos possui uma quantidade inválida.";
        public static readonly string UNKNOWN = "Erro desconhecido.";
    }
}