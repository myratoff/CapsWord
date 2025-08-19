

string[] sentence = { "How can mirrors be real if our eyes aren't real" };

char[] simvols = sentence[0].ToArray();

char capsWord;

string result = "";


for (int i = 0; i < sentence.Length; i++)
{
	for (int j = 0; j < simvols.Length; j++)
	{
		if (simvols[j] == ' ')
		{
			capsWord = char.ToUpper(simvols[j + 1]);
			simvols[j+1] = capsWord;
            
        }
		result = new string(simvols);  
    }
    
}
Console.Write(result);

