class Program
{
    static void Main()
    {
        Dictionary<string, int> edades = new Dictionary<string, int>();

        string rol = login();
        

        switch(rol)
        {
            case "admin":
                sistema("admin");
                break;

            case "cliente":
                sistema("cliente");
                break;
            default:
                Console.WriteLine(rol);
                break;
        }
    }

    static string login()
    {
        string usuario_admin = "admin@1234";
        string contraseña_admin = "admin12";

        string usuario_cliente = "cliente@1234";
        string contraseña_cliente = "cliente12";


        Console.WriteLine("Escribe el nombre de usuario");
        string usuario_ingresado = Console.ReadLine();

        Console.WriteLine("Escribe la contraseña");
        string contrseña_ingresado = Console.ReadLine();

        if (usuario_ingresado == usuario_admin && contrseña_ingresado == contraseña_admin)
        {
            return "admin";
        }
        else if (usuario_ingresado == usuario_cliente && contrseña_ingresado == contraseña_cliente)
        {
            return "cliente";
        }
        return "Nombre de usuario o contraseña incorrecta...";
    }


    static int sistema(string rol)
    {
        bool sistema = true;

        while (sistema)
        {
            if (rol == "admin")
            {
                Console.WriteLine("========== MENÚ ADMINISTRADOR ==========");
                Console.WriteLine("[1] Módulo de Ventas");
                Console.WriteLine("[2] Consumo Energético");
                Console.WriteLine("[3] Soporte Técnico");
                Console.WriteLine("[4] Gestión de Clientes");
                Console.WriteLine("[5] Gestión de Inventario");
                Console.WriteLine("[0] Cerrar sesión");

            }
            else
            {
                Console.WriteLine("============= MENÚ CLIENTE =============");
                Console.WriteLine("[1] Módulo de Ventas");
                Console.WriteLine("[2] Consumo Energético");
                Console.WriteLine("[3] Soporte Técnico");
                Console.WriteLine("[0] Cerrar sesión");
            }

            Console.WriteLine("Digita la operación que deseas");
            int opc = int.Parse(Console.ReadLine());

            switch ((opc, rol))
            {
                case (0, "admin"):
                case (0, "cliente"):
                    sistema = false;
                    Console.WriteLine("Saliste del sistema...");
                    break; 

                default:
                    Console.WriteLine("Operación Inválida");
                    break;
            }

        }
        return 0;
    }
}