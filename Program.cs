using System;
class P{
    static void Main(){
        bool mod =true;
        Console.WriteLine("Enter a number");
        int a=int.Parse(Console.ReadLine());
        if (a<=1) mod=false;
        for(int i=2;i<a;i++){
            if(a%i==0){
                mod=false;
                break;
            }
            
        }
        if(a==2){
            Console.WriteLine("prime number");
        }else if(mod){
            Console.WriteLine("Prime number");
        }else{
            Console.WriteLine("not a prime number");
        }
    }
}
