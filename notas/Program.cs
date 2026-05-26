static void Datos(int[] notas, ref double promedio, ref int mayor, ref int menor)
{
    int suma = 0;
    mayor = notas[0];
    menor = notas[0];
    for (int i = 0; i < notas.Length; i++)
    {
        suma = suma + notas[i];
        if (notas[i] > mayor)
        {
            mayor = notas[i];
        }
        if (notas[i] < menor)
        {
            menor = notas[i];
        }
    }
    promedio = (double)suma / notas.Length;
}
static int Aprobados(int[] notas)
{
    int contador = 0;
    for (int i = 0; i < notas.Length; i++)
    {
        if (notas[i] >= 12)
        {
            contador++;
        }
    }
    return contador;
}
{
    Console.Write("Cuantas notas?: ");
    int n = int.Parse(Console.ReadLine());
    int[] notas = new int[n];
    for (int i = 0; i < n; i++)
    {
        Console.Write("Nota " + (i + 1) + ": ");
        int nota = int.Parse(Console.ReadLine());
        while (nota < 0 || nota > 20)
        {
            Console.WriteLine("Nota invalida, ingrese una nota entre 0 y 20");
            Console.Write("Nota " + (i + 1) + ": ");
            nota = int.Parse(Console.ReadLine());
        }
        notas[i] = nota;
    }
    double promedio = 0;
    int mayor = 0;
    int menor = 0;
    Datos(notas, ref promedio, ref mayor, ref menor);     
    int aprobados = Aprobados(notas);
    int desaprobados = n - aprobados;
    double porA = (double)aprobados * 100 / n;
    double porD = (double)desaprobados * 100 / n;
    Console.WriteLine("  Reporte del Salón ");
    Console.Write("Notas ingresadas: [");
    for (int i = 0; i < n; i++)
    {
        Console.Write(notas[i]);
        if (i < n - 1)
        {
            Console.Write(", ");
        }
}
    Console.WriteLine("]");
    Console.WriteLine("Promedio: " + promedio);
    Console.WriteLine("Nota máxima: " + mayor);
    Console.WriteLine("Nota mínima: " + menor);
    Console.WriteLine("Aprobados: " + aprobados);
    Console.WriteLine("Desaprobados: " + desaprobados);
    Console.WriteLine("Porcentaje aprobados: " + porA + "%");
    Console.WriteLine("Porcentaje desaprobados: " + porD + "%");
}