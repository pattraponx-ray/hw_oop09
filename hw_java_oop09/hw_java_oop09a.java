import java.util.*;

public class Main {
    public static void main(String[] args) {
      var c = new Circle();
      c.printinfo();
      var cy = new Cylinder();
      cy.printinfo();
      
      var r = new Rectangle();
      r.printinfo();
      
      var p = new Polygon();
      p.printinfo();
  }
}
  //-------------------------------------------------abstract class
abstract class Shape {
  //-------------------------------------------------attribute
  protected String name;
  //-------------------------------------------------contructor
  public Shape(String name){
    this.name = name;
  }
  //-------------------------------------------------contructor
  public Shape(){
    this("Shape");
  } 
  //-------------------------------------------------area() -abstract
  public abstract double area();
  //-------------------------------------------------printinfo() -abstract
  public abstract void printinfo();
}

  //-------------------------------------------------Circle extends Shape 
class Circle extends Shape {
  //-------------------------------------------------attribute
  protected double radius;
  //-------------------------------------------------contructor
  public Circle(String name , double radius){
    super(name);
    this.radius = radius;
  }
  //-------------------------------------------------contructor แบบค่าเริ่มต้น
  public Circle(){this("Circle",10);}
  //-------------------------------------------------over area
  @Override
  public double area(){return Math.PI * (radius * radius);}
  //-------------------------------------------------over printinfo
  @Override
  public void printinfo(){
    System.out.println("========== Circle =========");
    System.out.println("Name: " + name);
    System.out.println("Radius: " + radius);
    System.out.println(String.format("Area: %.2f" , area())); //---------ทศนิยม 2 ตำแหน่ง
    //System.out.println("Area: " + area()); //---------------------แบบธรรมดา
  }
}
  //-------------------------------------------------Cylinder extends Circle
class Cylinder extends Circle {
  //-------------------------------------------------attribute
  protected double lenght;
  //-------------------------------------------------contructor
  public Cylinder(String name , double radius , double lenght){
    super(name, radius);
    this.lenght = lenght;
  }
  //-------------------------------------------------contructor แบบค่าเริ่มต้น
  public Cylinder(){this("Cylinder",10 , 10);}
  //-------------------------------------------------Operation Override  area() 
  @Override
  public double area(){
    return 2 * Math.PI * radius * (radius + lenght);
  }
  //-------------------------------------------------Operation Volume() 
  public double volume(){
    return Math.PI * (radius * radius) * lenght;
  }
  //-------------------------------------------------over printinfo
  @Override
  public void printinfo(){
    System.out.println("========== Cylinder =========");
    System.out.println("Name: " + name);
    System.out.println("Radius: " + radius + " Lenght: " + lenght);
    System.out.println(String.format("Area: %.2f" , area())); //---------ทศนิยม 2 ตำแหน่ง
    System.out.println(String.format("Volume: %.2f" , volume())); //---------ทศนิยม 2 ตำแหน่ง
  }
}

  //-------------------------------------------------Rectangle extends Shape 
class Rectangle extends Shape {
  //-------------------------------------------------attribute
  protected double width;
  protected double height;
  //-------------------------------------------------contructor
  public Rectangle(String name ,double width , double height){
    super(name);
    this.width = width; 
    this.height = height;
  }
  //-------------------------------------------------contructor แบบค่าเริ่มต้น
  public Rectangle(){
    this("Rectangle",10,10);
  }
  //-------------------------------------------------over area
  @Override
  public double area(){return width * height;}
  //-------------------------------------------------over printinfo
  @Override
  public void printinfo(){
    System.out.println("========== Rectangle =========");
    System.out.println("Name: " + name);
    System.out.println("Width: " + width);
    System.out.println("Height: " + height);
    System.out.println(String.format("Area: %.2f" , area())); //---------ทศนิยม 2 ตำแหน่ง
  }
}

  //-------------------------------------------------Polygon extends Rectangle
class Polygon extends Rectangle{
  //-------------------------------------------------attribute
  protected int n;
  //-------------------------------------------------contructor
  public Polygon(String name ,double width, double height , int n){
    super(name, width, height);
    this.n = n;
  }
  //-------------------------------------------------contructor แบบค่าเริ่มต้น
  public Polygon(){
    this("Polygon",10 , 10 ,5);
  }
  //-------------------------------------------------over area
  @Override
  public double area(){
    return (.5 * width * height) * n;
  }
  //-------------------------------------------------Operation Volume() 
  public double volume(){
    return area() * n;
  }
  //-------------------------------------------------over printinfo
  @Override
  public void printinfo(){
    System.out.println("========== Polygon =========");
    System.out.println("Name: " + name);
    System.out.println("Width: " + width);
    System.out.println("Height: " + height);
    System.out.println("N: " + n);
    System.out.println(String.format("Area: %.2f" , area())); //---------ทศนิยม 2 ตำแหน่ง
    System.out.println(String.format("Volume: %.2f" , volume())); //---------ทศนิยม 2 ตำแหน่ง
  }
}
