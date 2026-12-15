int[] bin = new int[8];
int dec, pow, decR = 0;
do
{
    Console.Write("Inserire un numero decimale tra 0 e 255 compresi: ");
    dec = int.Parse(Console.ReadLine());
    if (dec < 0 || dec > 255)
    {
        Console.WriteLine("Invalido, riprovare.");
    }
} while (dec < 0 || dec > 255);
for (int i = 7; i >= 0; i--)
{
    pow = (int)(Math.Pow(2, i));
    if (dec - pow >= 0)
    {
        dec -= pow;
        bin[bin.Length - 1 - i] = 1;
    }
    else
    {
        bin[bin.Length - 1 - i] = 0;
    }
}
Console.Write("Numero binario: ");
for (int i = 0; i < 8; i++)
{
    Console.Write(bin[i]);
}
