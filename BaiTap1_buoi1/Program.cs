Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=====CHUONG TRINH DOAN SO=====");
Random random = new Random();
int targetNumber = random.Next(100,999);

string targetString = targetNumber.ToString();

int attempt = 1, MAX_GUESS = 7;
string guess, feedback = "";
while(feedback!="+++" &&  attempt <= MAX_GUESS)
{
    Console.WriteLine("Lần đoán thứ {0}:", attempt);
    guess = Console.ReadLine();
    feedback= GetFeedback(targetString, guess);
    Console.WriteLine("Phản hồi từ máy tính: {0}", feedback);
    attempt++;

}

Console.WriteLine("Người chơi đã đoán {0} lần. Trò chơi kết thúc!", attempt - 1); ;
if(attempt > MAX_GUESS)
{
    Console.WriteLine("Bạn đã hết lượt đoán. Số vần đoán là: {0}", targetNumber);
}
else
{
    Console.WriteLine("Chúc mừng bạn đã đoán đúng!", attempt);
    Console.ReadLine();
}


static string GetFeedback(string target, string guess)
{
    string feedback = "";
    for (int i = 0; i < target.Length; i++)
    {
        if (target[i] == guess[i])
            feedback += "+";
        else if (target.Contains(guess[i].ToString()))
            feedback += "?";
    }
    return feedback;
}

