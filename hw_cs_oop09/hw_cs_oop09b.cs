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
			var d = new Dog();
			d.info();
			var td = new ThaiRidgeBack();
			td.info();
			var b = new Bird();
			b.info();
			var hm = new Hummingbird();
			hm.info();
			var f = new Fish();
			f.info();
			var ag = new AngleFish();
			ag.info();
		}
	}
	public enum Color {BLACK , WHITE , GREY, BROWN, DARK_BROWN , BLACK_STRIPES ,WHITE_STRIPES}
	public enum Size {SMALL , MEDIUM , LAGRE ,HUGE}
  //-------------------------------------------------abstract class	
	public abstract class Animal{ 
	  //-------------------------------------------------attribute
	  protected Color color { get; set; }
	  protected Size size { get; set; }
	  //-------------------------------------------------contructor
	  public Animal(Color color, Size size){ 
	    this.color = color;
	    this.size = size;
	  }
    //-------------------------------------------------sound abstract
    public abstract string sound();
    //-------------------------------------------------eat abstract
    public abstract string eat();
	}
	
	//-------------------------------------------------abstract class และ extends
	public abstract class Mammalia : Animal{
	  //-------------------------------------------------attribute
	  protected int numberBabie;
    //-------------------------------------------------contructor
    public Mammalia(Color color ,Size size, int numberBabie): base(color,size){
      this.numberBabie = numberBabie;
    }
    //-------------------------------------------------run abstract
    public abstract string run();
	}
  
	//-------------------------------------------------class extends
  public class Dog: Mammalia{
    //-------------------------------------------------attribute (fierce:boolean)
    protected bool fierce;
    //-------------------------------------------------contructor
    public Dog(Color color ,Size size , int numberBabie , bool fierce):base(color , size ,numberBabie){
      this.fierce = fierce;
    }
    //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
    public Dog():this(Color.BLACK_STRIPES, Size.LAGRE,6 , false){}
    //-------------------------------------------------bark
    public virtual  string bark(){ return "Woof Woof"; }
    //-------------------------------------------------bite
    public virtual  string bite(){ return "Cat"; }
    //-------------------------------------------------sound Override
    public override string sound(){ return "Ouuu"; }
    //-------------------------------------------------eat Override
    public override string eat(){ return "Bones"; }
    //-------------------------------------------------run Override
    public override string run(){ return "4 leg"; }
    //-------------------------------------------------info()
    public virtual  void info(){
      Console.WriteLine("=========== Dog ===========");
      Console.WriteLine($"color: {color}    | size: {size}  ");
      Console.WriteLine($"numberBabie: {numberBabie}  | fierce: {fierce}");
      Console.WriteLine($"bark: {bark()} | bite: {bite()}       | sound: {sound()}" );
      Console.WriteLine($"eat: {eat()}      | run: {run()}" );
    }
  }
  //-------------------------------------------------class extends 
  public class ThaiRidgeBack : Dog{
    //-------------------------------------------------attribute (Origin:str)
    protected string origin;
    //-------------------------------------------------contructor
    public ThaiRidgeBack(Color color ,Size size , int numberBabie , bool fierce , string origin):base(color , size ,numberBabie ,fierce){
      this.origin = origin;
    }
    //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
    public ThaiRidgeBack():this(Color.WHITE, Size.HUGE,6 , false , "Thai"){}
    //-------------------------------------------------bark
    public override string bark(){ return "Woof Woof"; }
    //-------------------------------------------------bite
    public override string bite(){ return "Cat"; }
    //-------------------------------------------------sound Override
    public override string sound(){ return "Ouuu"; }
    //-------------------------------------------------eat Override
    public override string eat(){ return "Bones"; }
    //-------------------------------------------------run Override
    public override string run(){ return "4 leg"; }
    //-------------------------------------------------info()
    public override void info(){
      Console.WriteLine("=========== ThaiRidgeBack ===========");
      Console.WriteLine($"color: {color}    | size: {size}  ");
      Console.WriteLine($"numberBabie: {numberBabie}  | fierce: {fierce}");
      Console.WriteLine($"bark: {bark()} | bite: {bite()}       | sound: {sound()}" );
      Console.WriteLine($"eat: {eat()}      | run: {run()}" );
    }
  }
  
    //-------------------------------------------------abstract class
  public abstract class Aver:Animal {
    //-------------------------------------------------contructor
    public Aver(Color color, Size size):base(color , size){}
    //-------------------------------------------------fly()
    public abstract string fly();
  }

  //-------------------------------------------------abstract class extends
  public class Bird:Aver{
    //-------------------------------------------------attribute (egg:str)
    protected string egg;
    //-------------------------------------------------contructor
    public Bird(Color color, Size size, string egg):base(color , size){
      this.egg = egg;
    }
    //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
    public Bird():this(Color.WHITE, Size.HUGE, "SmallEgg"){}
    //-------------------------------------------------fly() override
    public override string fly(){ return "pub pub";  }
    //-------------------------------------------------sound override
    public override string sound() { return "jib jib"; }
    //-------------------------------------------------eat override
    public override string eat() { return "zeed"; }
    //-------------------------------------------------info virtual
    public virtual void info(){
      Console.WriteLine("=========== Bird ===========");
      Console.WriteLine($"color: {color}    | size: {size}  ");
      Console.WriteLine($"egg: {egg}");
      Console.WriteLine($"eat: {eat()} | sound: {sound()}" );
      Console.WriteLine($"fly: {fly()}" );
    }
  } 
  //-------------------------------------------------abstract class extends
  public class Hummingbird:Bird{
    //-------------------------------------------------contructor
    public Hummingbird(Color color, Size size, string egg):base(color , size,egg){}
    //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
    public Hummingbird():this(Color.WHITE, Size.HUGE, "HummingbirdEgg"){}
    //-------------------------------------------------fly() override
    public override string fly(){ return "pub pub";  }
    //-------------------------------------------------sound override
    public override string sound() { return "jib jib"; }
    //-------------------------------------------------eat override
    public override string eat() { return "zeeds"; }
    //-------------------------------------------------info virtual
    public override void info(){
      Console.WriteLine("=========== HummingbirdEgg ===========");
      Console.WriteLine($"color: {color}    | size: {size}  ");
      Console.WriteLine($"egg: {egg}");
      Console.WriteLine($"eat: {eat()} | sound: {sound()}" );
      Console.WriteLine($"fly: {fly()}" );
    }
  } 
  
    //-------------------------------------------------abstract class
  public abstract class Osteicthyes:Animal{
    //-------------------------------------------------contructor
    public Osteicthyes(Color color , Size size):base(color, size){}
    //-------------------------------------------------swimming
    public abstract string  swimming();
  }
  
  //-------------------------------------------------class extends
  public class Fish:Osteicthyes{
    //-------------------------------------------------attribute (waterGroup:str)
    protected string waterGroup;
    //-------------------------------------------------contructor
    public Fish(Color color , Size size, string waterGroup):base(color, size){
      this.waterGroup = waterGroup;
    }
    //-------------------------------------------------contructor เริ่มต้น
    public Fish():this(Color.GREY, Size.SMALL,"FishGroup"){}
    //-------------------------------------------------sound over
    public override string sound(){return "Bung Bung!";}
    //-------------------------------------------------eat over
    public override string eat(){return "Small Fish";}
    //-------------------------------------------------swimming over
    public override string swimming(){return "???";}
    //-------------------------------------------------info virtual
    public virtual void info(){
      Console.WriteLine("=========== Fish ===========");
      Console.WriteLine($"color: {color}    | size: {size}  ");
      Console.WriteLine($"waterGroup: {waterGroup}");
      Console.WriteLine($"eat: {eat()} | sound: {sound()}" );
      Console.WriteLine($"swimming: {swimming()}" );
    }
  }
  //-------------------------------------------------class extends
  public class AngleFish:Fish{
    //-------------------------------------------------attribute (location:str)
    protected string location;
    //-------------------------------------------------contructor
    public AngleFish(Color color , Size size, string waterGroup, string location):base(color, size, waterGroup){
      this.location = location;
    }
    //-------------------------------------------------contructor เริ่มต้น
    public AngleFish():this(Color.GREY, Size.SMALL,"AngleFishGroup", "Deep"){}
    //-------------------------------------------------sound over
    public override string sound(){return "Bung Bung!";}
    //-------------------------------------------------eat over
    public override string eat(){return "Small Fish";}
    //-------------------------------------------------swimming over
    public override string swimming(){return "???";}
    //-------------------------------------------------info virtual
    public override void info(){
      Console.WriteLine("=========== AngleFish ===========");
      Console.WriteLine($"color: {color}    | size: {size}  ");
      Console.WriteLine($"waterGroup: {waterGroup} | location: {location}");
      Console.WriteLine($"eat: {eat()} | sound: {sound()}" );
      Console.WriteLine($"swimming: {swimming()}" );
    }
  }

}