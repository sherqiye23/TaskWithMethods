Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Kitab etiketi çap et
string CreateBookLabel(string bookName, string bookWriter)
{
    return $"Kitabın adı: {bookName} \nKitabın müəllifi: {bookWriter}";
}
//Console.WriteLine(CreateBookLabel("Məlikməmmədin nağılı", "J. K. Rowling"));
void PrintBookLabel(string bookName, string bookWriter)
{
    Console.WriteLine($"Kitabın adı: {bookName} \nKitabın müəllifi: {bookWriter}");
}
//PrintBookLabel("Məlikməmmədin nağılı", "J. K. Rowling");

// 2. Sifarişin məbləğini hesabla
decimal CalculateTotal(double price, int count)
{
    decimal decimalPrice = (decimal)price;
    decimal total = Math.Round(decimalPrice * count, 2);
    return total;
}
//Console.WriteLine(CalculateTotal(9.2, 3));
void PrintOrderTotal(double price, int count)
{
    double total = Math.Round(price * count, 2);
    Console.WriteLine($"ümumi məbləğ: {total}");
}
//PrintOrderTotal(3.4, 6);

// 3. Yığım planını göstər
string CreateSavingsPlan(double amount, int days)
{
    string result = "";

    for (int i = 1; i <= days; i++)
    {
        double total = Math.Round(i * amount, 2);
        result += $"{i}-ci gün yığılan məbləğ - {total}\n";
    }
    return result;
}
//Console.WriteLine(CreateSavingsPlan(12.2, 4));

void PrintSavingsPlan(double amount, int days)
{
    string result = "";

    for (int i = 1; i <= days; i++)
    {
        double total = Math.Round(i * amount, 2);
        result += $"{i}-ci gün yığılan məbləğ - {total}\n";
    }
    Console.WriteLine(result);
}
//PrintSavingsPlan(12.2, 4);

// 4. Şifrənin tələblərə uyğunluğunu yoxla
bool IsValidPassword(string password)
{
    int[] nums = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
    if (password.Length >= 8)
    {
        foreach (var symbol in password)
        {
            foreach (var item in nums)
            {
                if (symbol.ToString() == item.ToString())
                {
                    return true;
                }
            }
        }
    }
    return false;
}
//Console.WriteLine(IsValidPassword("Sal212amr32sa1mam12s"));

void PrintPasswordResult(string password)
{
    int[] nums = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
    bool isValid = false;
    foreach (var symbol in password)
    {
        foreach (var item in nums)
        {
            if (symbol.ToString() == item.ToString())
            {
                isValid = true;
                break;
            }
        }
    }
    if (isValid && password.Length >= 8) Console.WriteLine("Şifrə uyğundur.");
    else Console.WriteLine("Şifrə uyğun deyil.");
}
//PrintPasswordResult("Sal12a31mü");

// 5. Kino biletləri üçün qəbz hazırla
decimal GetTicketPrice(byte age)
{
    if (age < 12) return 4;
    else if (age >= 12 && age <= 64) return 8;
    else return 6;
}
decimal CalculateGroupTotal(byte[] arr)
{
    decimal sum = 0;
    foreach (byte age in arr)
    {
        decimal price = GetTicketPrice(age);
        sum += price;
    }
    return sum;
}
//byte[] ages = [3, 76, 23];
//decimal total = CalculateGroupTotal(ages);
//Console.WriteLine($"Bilet sayı - {ages.Length}");
//Console.WriteLine($"Ümumi məbləğ - {total} AZN");

void PrintReceipt(byte[] arr)
{
    decimal sum = 0;
    int count = arr.Length;
    foreach (byte age in arr)
    {
        decimal price = 0;
        if (age < 12) price = 4;
        else if (age >= 12 && age <= 64) price = 8;
        else price = 6;
        sum += price;
    }
    Console.WriteLine($"Bilet sayı - {count} \nÜmumi məbləğ - {sum} manat");
}
//PrintReceipt([3, 76, 23]);

// 6. Massivin ədədi ortasını hesabla
double CalculateAverage(int[] arr)
{
    double sum = 0;
    foreach (int num in arr) sum += num;
    double average = sum / arr.Length;
    return average;
}
//Console.WriteLine(CalculateAverage([3, 5, -12, 2, 0]));
void PrintAverage(int[] arr)
{
    double sum = 0;
    foreach (int num in arr)
    {
        sum += num;
    }
    double average = sum / arr.Length;
    Console.WriteLine(average);
}
//PrintAverage([3, 5, -12, 2, 0]);

// 7. Mənfi ədədləri sıfırla əvəz et
int[] ReplaceNegativesWithZero(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < 0) arr[i] = 0;
    }
    return arr;
}
//int[] result = ReplaceNegativesWithZero([3, 5, -12, 2, 0, -3]);
//foreach (int num in result) Console.WriteLine(num);

void PrintWithNegativesReplaced(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < 0) arr[i] = 0;
    }
    Console.WriteLine(string.Join(", ", arr));
}
//PrintWithNegativesReplaced([3, 5, -12, 2, 0, -3]);

// 8. Gündəlik temperatur fərqlərini hesabla
int[] GetTemperatureChanges(int[] arr)
{
    int[] newArr = new int[arr.Length - 1];
    for (int i = 1; i < arr.Length; i++)
    {
        newArr[i - 1] = arr[i] - arr[i - 1];
    }
    return newArr;
}
//int[] result = GetTemperatureChanges([18, 21, 19, 19]);
//foreach (int temp in result) Console.WriteLine(temp);

void PrintTemperatureChanges(int[] arr)
{
    int[] newArr = new int[arr.Length - 1];
    for (int i = 1; i < arr.Length; i++)
    {
        newArr[i - 1] = arr[i] - arr[i - 1];
    }
    Console.WriteLine(string.Join(", ", newArr));
}
//PrintTemperatureChanges([18, 21, 19, 19]);