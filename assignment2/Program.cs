//q1
double[] prices = { 25.5, 40.0, 33.75 };
Console.WriteLine(prices[1]);

//q2
int[,] shelfcopies =
{
    {3,5},
    {1,4 }
};
Console.WriteLine(shelfcopies[1, 0]);

//q3
static void PrintWelcomeMessage()
{
    Console.WriteLine("Welcome to the Library!");
}

PrintWelcomeMessage();

//q4
static void PrintBookTitle(string title)
{
    Console.WriteLine("book title : " + title);
}
PrintBookTitle("clean code");

//q5

static void AddBonusPages(int pages)
{
    pages += 50;
}
int pages = 400;
AddBonusPages(pages);
Console.WriteLine(pages);

//q6
static void ApplyDiscount(double[] prices)
{
    prices[0] -= 5;
}
double[] prices = { 25.5, 40.0 };
ApplyDiscount(prices);
Console.WriteLine(prices[0]);

//q7
static void AddBonusPagesByRef(ref int pages)
{
    pages += 50;
}
int pages = 400;
AddBonusPagesByRef(ref pages);
Console.WriteLine(pages);

//q8



static void ReplaceArray(ref double[] prices)
{
    prices = new double[] { 10.0, 12.5, 15.0 };
}
double[] prices = { 25.5, 40.0 };
ReplaceArray(ref prices);
Console.WriteLine(prices.Length);

//q9
static void PrintBookInfo(string title, int pages = 300)
{
    Console.WriteLine("title : " + title + "pages : " + pages);
}

PrintBookInfo("clean code");
PrintBookInfo("clean code", 500);

//q10

PrintBookInfo(600,"clean code");