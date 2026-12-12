using System;

namespace HelloWorld;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("REPORTES DE LA TIENDITA");
        Console.Write("1. Tabla de precios por cantidad\n2. Ventas de la semana\n3.Total de pcz en promocion\n4. Salir\nELIGE UNA OPCION:");
        int dec=int.Parse(Console.ReadLine());
        
        
        switch(dec){
            case 1:
            Console.WriteLine("Ingresa el precio");
            double precio=double.Parse(Console.ReadLine());
            for(int i=1;i<=10;i++){
                double descuento=(precio*i)*(.10);
                if(i>=6){
                    Console.WriteLine($"{i} pieza(s) = {(precio*i)-descuento} (Con descuento)");
                }else{
                    Console.WriteLine($"{i} pieza(s) = {(precio*i)}");
                }
                
            }
            break;
            case 2:
            
            double total=0;
            int cont=0;
            double alta=0;
            double venta;
            int dia=0;
            for(int i=1;i<=7;i++){
                venta=double.Parse(Console.ReadLine());
                if(venta>alta){
                    alta=venta;
                     dia=i;
                }
                 total=total+venta;
                 if(venta>1000){
                     cont++;
                 }
                 
            }
            Console.Write($"Total: {total}\nPromedio: {total/10}\nVenta mas alta: {alta} Dia: {dia}\nDias con venta mayor a 1000: {cont}");
            break;
            case 3:
            int pczr=0;
            long producto=1;
            int par=0;
            int inpar=0;
            Console.Write("Ingrese la duracion de la promocion:");
            int n=int.Parse(Console.ReadLine());
            if(n<1||n>20){
                Console.WriteLine("Opcion invalida");
            }else{
            for (int i=1;i<=n;i++){
                producto=producto*i;
                pczr=pczr+i;
                Console.WriteLine($"Dia {i} se regalaron {i} pieza (s)");
                if(i%2==0){
                    par++;
                }else{
                    inpar++;
                }
            }
            }
            Console.WriteLine($"Total de piezas regaladas {pczr}\nProductos de los dias: {producto}\nDias pares: {par}\nDias inpares: {inpar}");
            break;
            case 4:
            Console.WriteLine("Gracias por usar los reportes de la tiendita");
            break;
        }
    }
}
