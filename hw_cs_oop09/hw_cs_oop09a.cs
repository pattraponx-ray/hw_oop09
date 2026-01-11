using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HelloWorld
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var c = new Circle();
			c.Printinfo();
			var cy = new Cylinder();
			cy.Printinfo();
			var r = new Rectangle();
			r.Printinfo();
			var p = new Polygon();
			p.Printinfo();
		}
		
	}
	 //-------------------------------------------------abstract class
	public abstract class  Shape {
	 //-------------------------------------------------attribute 
	 protected string Name {get; }  
	 //-------------------------------------------------contruc
	 public Shape(string name){
	   this.Name = name;
	 }
	 //-------------------------------------------------area() -abstract
	 public abstract double Area { get; }
	 //-------------------------------------------------printinfo() -abstract
	 public abstract void Printinfo();
	}
  
	  //-------------------------------------------------Circle extends Shape
	public class Circle :Shape{
	  //-------------------------------------------------attribute / contruc
	  protected double Radius {get; set;}
	  //-------------------------------------------------contruc
	  public Circle(string name ,double radius): base(name){
	    this.Radius = radius;
	  }
	  //-------------------------------------------------contruc
	  public Circle():this("Circle",10){}
	  //-------------------------------------------------area() -abstract
	  public override double Area => Math.PI * (Radius * Radius);
	  //-------------------------------------------------printinfo() -abstract
	  public override void Printinfo(){
	    Console.WriteLine("========== Circle ==========");
	    Console.WriteLine($"Name:  {Name}");
	    Console.WriteLine($"Radius:  {Radius}");
	    Console.WriteLine($"Area:  {Area:0.00}"); //-------------------เอาทศนิยม2ตัว :0.00
	  }
	}
	
	//-------------------------------------------------Cylinder extends Circle
	public class Cylinder:Circle{
	  //-------------------------------------------------attribute / contructor
	  protected double Length {get; set;}
	  //-------------------------------------------------contruc
	  public Cylinder(string name ,double radius , double length):base(name, radius){
	    this.Length = length;
	  }
	  public Cylinder():this("Cylinder" , 10 , 10){}
	  //-------------------------------------------------over area
	  public override double Area => 2 * Math.PI * Radius * (Radius + Length);
	  //-------------------------------------------------volume
	  public double Volume => Math.PI * (Radius * Radius) * Length;
    //-------------------------------------------------over printinfo
    public override void Printinfo(){
	    Console.WriteLine("========== Cylinder ==========");
	    Console.WriteLine($"Name:  {Name}");
	    Console.WriteLine($"Radius:  {Radius}   Length: {Length}");
	    Console.WriteLine($"Area:  {Area:0.00}"); //-------------------เอาทศนิยม2ตัว :0.00
	    Console.WriteLine($"Volome:  {Volume:0.00}"); //-------------------เอาทศนิยม2ตัว :0.00
	  }
	}
	
	  //-------------------------------------------------Rectangle extends Shape
	public class Rectangle:Shape{
	  //-------------------------------------------------attribute
	  protected double Width {get; set;}
	  protected double Height {get; set;}
    //-------------------------------------------------contructor
    public Rectangle(string name , double width , double height): base(name){
      this.Width = width;
      this.Height = height;
    }
    public Rectangle():this("Rectangle" , 10 , 10){}
    //-------------------------------------------------over area
    public override double Area => Width * Height ;
    //-------------------------------------------------over printinfo
    public override void Printinfo(){
      Console.WriteLine("========== Rectangle ==========");
	    Console.WriteLine($"Name:  {Name}");
	    Console.WriteLine($"Width:  {Width}   Height: {Height}");
	    Console.WriteLine($"Area:  {Area:0.00}"); //-------------------เอาทศนิยม2ตัว :0.00
    }
	}
	  //-------------------------------------------------Polygon extends Rectangle
	public class Polygon:Rectangle{
	  //-------------------------------------------------attribute
	  protected int N {get; set;}
    //-------------------------------------------------contructor
    public Polygon(string name ,double width ,double height ,int n): base(name ,width ,height){
      this.N = n;
    }
    public Polygon():this("Polygon" , 10 , 10 ,5){}
	  //-------------------------------------------------over area
	  public override double Area => (0.5 * Width * Height) * N;
	  //-------------------------------------------------volume
	  public double Volume => Area * Height;
    //-------------------------------------------------over printinfo
    public override void Printinfo(){
	    Console.WriteLine("========== Polygon ==========");
	    Console.WriteLine($"Name:  {Name}");
	    Console.WriteLine($"Width:  {Width}   Height: {Height}   N: {N}");
	    Console.WriteLine($"Area:  {Area:0.00}"); //-------------------เอาทศนิยม2ตัว :0.00
	    Console.WriteLine($"Volome:  {Volume:0.00}"); //-------------------เอาทศนิยม2ตัว :0.00
	  }
  }
}