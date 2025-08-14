using System;
using System.IO;
class Program{
    static void Main(string[] args){
        var values = new[]{1000,900,500,400,100,90,50,40,10,9,5,4,1};
        var symbols = new[]{"M","CM","D","CD","C","XC","L","XL","X","IX","V","IV","I"};
        foreach(var line in File.ReadLines(args[0])){
            int number = int.Parse(line);
            var roman = "";
            for(int i = 0; i < values.Length; i++){
                while(number >= values[i]){
                    roman += symbols[i];
                    number -= values[i];
                }
            }
            Console.WriteLine(roman);
        }
    }
}
