using LocadoraCarros;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void salvarDados(List<CarroAluguel> listaCarros, string nomeArquivo)
    {
        using (StreamWriter writer = new StreamWriter(nomeArquivo))
        {
            foreach (CarroAluguel c in listaCarros)
            {
                writer.WriteLine($"{c.modelo};{c.placa};{c.ano};{c.valorDiaria};{c.alugado}");
            }
        }
        Console.WriteLine("Dados salvos com sucesso!");
    }

    static void carregarDados(List<CarroAluguel> listaCarros, string nomeArquivo)
    {
        if (File.Exists(nomeArquivo))
        {
            string[] linhasDoArquivo = File.ReadAllLines(nomeArquivo);
            foreach (string linha in linhasDoArquivo)
            {
                string[] campos = linha.Split(';');
                CarroAluguel c = new CarroAluguel();
                c.modelo = campos[0];
                c.placa = campos[1];
                c.ano = int.Parse(campos[2]);
                c.valorDiaria = double.Parse(campos[3]);
                c.alugado = bool.Parse(campos[4]);
                listaCarros.Add(c);
            }
            Console.WriteLine("Dados carregados com sucesso!");
        }
        else
        {
            Console.WriteLine("Arquivo CSV não encontrado :(");
        }
    }

    static void addCarro(List<CarroAluguel> listaCarros)
    {
        CarroAluguel novoCarro = new CarroAluguel();
        Console.WriteLine(" CADASTRAR NOVO CARRO ");
		
        Console.Write("Modelo do veículo: ");
        novoCarro.modelo = Console.ReadLine();
        
		Console.Write("Placa do veículo: ");
        novoCarro.placa = Console.ReadLine();
        
		Console.Write("Ano de fabricação: ");
        novoCarro.ano = int.Parse(Console.ReadLine());
        
		Console.Write("Valor da diária (R$): ");
        novoCarro.valorDiaria = double.Parse(Console.ReadLine());
        
		Console.Write("Está alugado no momento? (1-Sim / 2-Não): ");
        int opAlugado = int.Parse(Console.ReadLine());
        novoCarro.alugado = (opAlugado == 1);
        
		listaCarros.Add(novoCarro);
        Console.WriteLine("Carro cadastrado com sucesso!");
    }

    static void mostrarCarros(List<CarroAluguel> listaCarros)
    {
        Console.WriteLine(" FROTA COMPLETA DE VEÍCULOS ");
        for (int i = 0; i < listaCarros.Count; i++)
        {
            string status = listaCarros[i].alugado ? "ALUGADO" : "DISPONÍVEL";
            Console.WriteLine($"[{i + 1}] {listaCarros[i].modelo} | Placa: {listaCarros[i].placa} | Ano: {listaCarros[i].ano} | Diária: R$ {listaCarros[i].valorDiaria:F2} | Status: {status}");
        }
    }

    static bool buscarPorPlaca(List<CarroAluguel> listaCarros, string placaBusca)
    {
        bool encontrado = false;
        for (int i = 0; i < listaCarros.Count; i++)
        {
            if (listaCarros[i].placa.ToUpper() == placaBusca.ToUpper())
            {
                string status = listaCarros[i].alugado ? "ALUGADO" : "DISPONÍVEL";
                Console.WriteLine($"Modelo: {listaCarros[i].modelo} | Placa: {listaCarros[i].placa} | Ano: {listaCarros[i].ano} | Diária: R$ {listaCarros[i].valorDiaria:F2} | Status: {status}");
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("Nenhum carro encontrado com essa placa.");
        }
        return encontrado;
    }

    static void verificarMaiorMenorValor(List<CarroAluguel> listaCarros)
    {
        if (listaCarros.Count == 0)
        {
            Console.WriteLine("Não há carros cadastrados.");
            return;
        }
        CarroAluguel carroMaior = listaCarros[0];
        CarroAluguel carroMenor = listaCarros[0];
        for (int i = 1; i < listaCarros.Count; i++)
        {
            if (listaCarros[i].valorDiaria > carroMaior.valorDiaria)
                carroMaior = listaCarros[i];
			
            if (listaCarros[i].valorDiaria < carroMenor.valorDiaria)
                carroMenor = listaCarros[i];
        }
        Console.WriteLine(" CARRO COM MAIOR DIÁRIA ");
        exibirCarro(carroMaior);
		
        Console.WriteLine(" CARRO COM MENOR DIÁRIA ");
        exibirCarro(carroMenor);
    }

    static void exibirCarro(CarroAluguel carro)
    {
        string status = carro.alugado ? "ALUGADO" : "DISPONÍVEL";
        Console.WriteLine($"Modelo: {carro.modelo} | Placa: {carro.placa} | Ano: {carro.ano} | Diária: R$ {carro.valorDiaria:F2} | Status: {status}");
    }

    static void mostrarCarrosDisponiveis(List<CarroAluguel> listaCarros)
    {
        Console.WriteLine(" CARROS DISPONÍVEIS ");
        bool encontrou = false;
        foreach (CarroAluguel carro in listaCarros)
        {
            if (!carro.alugado)
            {
                exibirCarro(carro);
                encontrou = true;
            }
        }
        if (!encontrou) Console.WriteLine("Não há carros disponíveis.");
    }

    static void mostrarCarrosAlugados(List<CarroAluguel> listaCarros)
    {
        Console.WriteLine(" CARROS ALUGADOS ");
        bool encontrou = false;
        foreach (CarroAluguel carro in listaCarros)
        {
            if (carro.alugado)
            {
                exibirCarro(carro);
                encontrou = true;
            }
        }
        if (!encontrou) Console.WriteLine("Não há carros alugados.");
    }

    static int menu()
    {
        Console.WriteLine(" SISTEMA DE ALUGUEL DE CARROS ");
        Console.WriteLine("1 - Cadastrar Novo Carro");
        Console.WriteLine("2 - Mostrar Todos os Carros da Frota");
        Console.WriteLine("3 - Buscar Carro pela Placa");
        Console.WriteLine("4 - Verificar Carro de Maior e Menor Valor de Aluguel");
        Console.WriteLine("5 - Mostrar Apenas Carros Disponíveis");
        Console.WriteLine("6 - Mostrar Apenas Carros Alugados");
        Console.WriteLine("0 - Salvar e Sair");
        Console.Write("Escolha uma opção: ");
        return int.Parse(Console.ReadLine());
    }

    static void Main()
    {
        List<CarroAluguel> listaCarros = new List<CarroAluguel>();
        carregarDados(listaCarros, "carros.csv");
        int opcao;
        do
        {
            opcao = menu();
            switch (opcao)
            {
                case 1:
                    addCarro(listaCarros);
                    break;
                case 2:
                    mostrarCarros(listaCarros);
                    break;
                case 3:
                    Console.Write("Digite a placa do carro: ");
                    string placaBusca = Console.ReadLine();
                    buscarPorPlaca(listaCarros, placaBusca);
                    break;
                case 4:
                    verificarMaiorMenorValor(listaCarros);
                    break;
                case 5:
                    mostrarCarrosDisponiveis(listaCarros);
                    break;
                case 6:
                    mostrarCarrosAlugados(listaCarros);
                    break;
                case 0:
                    Console.WriteLine("Salvando dados e encerrando...");
                    salvarDados(listaCarros, "carros.csv");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
            if (opcao != 0)
            {
                Console.WriteLine("Pressione uma tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        } while (opcao != 0);
    }
}
