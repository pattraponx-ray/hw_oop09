import java.util.*;

public class Main {
    public static void main(String[] args) {
      var d = new Dog();
      d.info();
      var td = new ThaiRidgeBack();
      td.info();
      var b = new Bird();
      b.info();
      var hb = new HummingBird();
      hb.info();
      var f = new Fish();
      f.info();
      var ag = new AngleFish();
      ag.info();
  }
}
enum Color {BLACK , WHITE , GREY, BROWN, DARK_BROWN , BLACK_STRIPES ,WHITE_STRIPES}

enum Size {SMALL , MEDIUM , LAGRE ,HUGE}

abstract class Animal{
  //-------------------------------------------------attribute
  protected Color color;
  protected Size size;
  //-------------------------------------------------contructor
  public Animal(Color color, Size size){
    this.color = color;
    this.size = size;
  }
  public Animal(){this(Color.WHITE , Size.SMALL);}
  //-------------------------------------------------sound
  abstract String sound();
  //-------------------------------------------------eat
  abstract String eat();
} 

  //-------------------------------------------------abstract class
abstract class Mammalia extends Animal {
  //-------------------------------------------------attribute
  protected int numberBabies;
  //-------------------------------------------------contructor
  public Mammalia(Color color , Size size , int numberBabies){
    super(color , size);
    this.numberBabies = numberBabies;
  }
  public Mammalia(){this(Color.BLACK, Size.SMALL , 3 ); }
  //-------------------------------------------------sound abstract
  abstract String run();
}
  //-------------------------------------------------class extends
class Dog extends Mammalia {
  //-------------------------------------------------attribute (fierce:boolean)
  protected boolean fierce;
  //-------------------------------------------------contructor
  public Dog(Color color , Size size , int numberBabies ,boolean fierce){
    super(color , size, numberBabies);
    this.fierce = fierce;
  }
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
  public Dog(){this(Color.WHITE , Size.SMALL , 4 , true);}
  //-------------------------------------------------bark
  public String bark(){ return "true"; }
  //-------------------------------------------------bite
  public String bite(){ return "true"; }
  //-------------------------------------------------sound Override
  @Override 
  public String sound(){ return "Woof Woof"; }
  //-------------------------------------------------eat Override
  @Override
  public String eat(){ return "eat bones"; }
  //-------------------------------------------------run Override
  @Override
  public String run(){ return "rum 4 leg"; }
  //-------------------------------------------------info()
  public void info(){
    System.out.println("========== Dog ==========");
    System.out.println("color: " + color + "     | Size: " + size);
    System.out.println("numberBabies: " + numberBabies + "  | fierce: " + fierce);
    System.out.println("bark: " + bark() + "       | bite: " + bite());
    System.out.println("sound: " + sound() + " | eat: " + eat());
    System.out.println("run: " + run());
  }
}

  //-------------------------------------------------class extends
class ThaiRidgeBack extends Dog{
  //-------------------------------------------------attribute (Origin:str)
  protected String origin;
  //-------------------------------------------------contructor
  public ThaiRidgeBack(Color color , Size size , int numberBabies ,boolean fierce ,String origin){
    super(color , size, numberBabies ,fierce);
    this.origin = origin;
  }
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
  public ThaiRidgeBack() { this(Color.WHITE , Size.LAGRE , 5 , true , "Thai"); }
  //-------------------------------------------------bark
  @Override
  public String bark(){ return "true"; }
  //-------------------------------------------------bite
  @Override
  public String bite(){ return "true"; }
  //-------------------------------------------------sound Override
  @Override 
  public String sound(){ return "Woof Woof"; }
  //-------------------------------------------------eat Override
  @Override
  public String eat(){ return "eat bones"; }
  //-------------------------------------------------run Override
  @Override
  public String run(){
    return "rum 4 leg";
  }
  //-------------------------------------------------info()
  public void info(){
    System.out.println("========== ThaiRidgeBack ==========");
    System.out.println("color: " + color + "     | Size: " + size);
    System.out.println("numberBabies: " + numberBabies + "  | fierce: " + fierce +"  | origin: " + origin);
    System.out.println("bark: " + bark() + "       | bite: " + bite());
    System.out.println("sound: " + sound() + " | eat: " + eat());
    System.out.println("run: " + run());
  }
}

  //-------------------------------------------------abstract class
abstract class Aves extends Animal{
  //-------------------------------------------------contructor
  public Aves(Color color , Size size ){ super(color, size);}
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
  public Aves(){ this(Color.WHITE , Size.MEDIUM); }
  //-------------------------------------------------Fly
  abstract String fly();
}

//-------------------------------------------------class extends
class Bird extends Aves {
  //-------------------------------------------------attribute (egg:str)
  protected String egg;
  //-------------------------------------------------contructor
  public Bird(Color color , Size size , String egg){ 
    super(color, size);
    this.egg = egg;
  }
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
  public Bird(){ this(Color.WHITE , Size.SMALL , "4"); }
  //-------------------------------------------------fly() Over
  @Override
  public String fly(){ return "Pub Pub"; }
  //-------------------------------------------------sound() Over
  @Override
  public String sound(){ return "jib jib"; }
  //-------------------------------------------------eat() Over
  @Override
  public String eat(){ return "zeeds"; }
  //-------------------------------------------------info() 
  public void info(){
    System.out.println("========== Bird ==========");
    System.out.println("color: " + color + "     | Size: " + size);
    System.out.println("egg: " + egg );
    System.out.println("fly: " + fly());
    System.out.println("sound: " + sound() + " | eat: " + eat());
  }
}


class HummingBird extends Bird {
  //-------------------------------------------------contructor
  public HummingBird(Color color , Size size , String egg){ 
    super(color, size, egg);
  }
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
  public HummingBird(){ this(Color.WHITE , Size.SMALL , "5"); }
  //-------------------------------------------------fly() Over
  @Override
  public String fly(){ return "Pub Pub"; }
  //-------------------------------------------------sound() Over
  @Override
  public String sound(){ return "jib jib"; }
  //-------------------------------------------------eat() Over
  @Override
  public String eat(){ return "zeeds"; }
  //-------------------------------------------------info() 
  public void info(){
    System.out.println("========== HummingBird ==========");
    System.out.println("color: " + color + "     | Size: " + size);
    System.out.println("egg: " + egg );
    System.out.println("fly: " + fly());
    System.out.println("sound: " + sound() + " | eat: " + eat());
  }
}

//-------------------------------------------------abstract class
abstract class Osteichthyes extends Animal{
  public Osteichthyes(Color color , Size size ){
    super(color, size);
  }
  //-------------------------------------------------swimming
  abstract String swimming();
}

//-------------------------------------------------class extends
class Fish extends Osteichthyes{
  //-------------------------------------------------attribute
  protected String waterGroup;
  //-------------------------------------------------contructor
  public Fish(Color color , Size size , String waterGroup){
    super(color, size);
    this.waterGroup = waterGroup;
  }
  public Fish(){ this(Color.GREY , Size.HUGE , "Yes"); }
  //-------------------------------------------------sound
  @Override
  public String sound(){ return "Bung Bung"; }
  //-------------------------------------------------eat
  @Override
  public String eat(){ return "?"; }
  //------------------------------------------------- swimming
  @Override
  public String swimming(){ return "Can swimming"; }
  //-------------------------------------------------info
  public void info(){
    System.out.println("========== Fish ==========");
    System.out.println("color: " + color + "     | Size: " + size);
    System.out.println("sound: " + sound() + " | eat: " + eat());
    System.out.println("swimming: " + swimming() );
    System.out.println("waterGroup: " + waterGroup);
  }
}

//-------------------------------------------------class extends
class AngleFish extends Fish {
  //-------------------------------------------------attribute (location:str)
  protected String location;
  //-------------------------------------------------contructor
  public AngleFish(Color color , Size size , String waterGroup , String location){
    super(color, size ,waterGroup);
    this.location = location;
  }
  //-------------------------------------------------contructor start
  public AngleFish(){ this(Color.GREY , Size.HUGE , "Yes" , "Deep"); }
  //-------------------------------------------------sound
  @Override
  public String sound(){ return "Bung Bung"; }
  //-------------------------------------------------eat
  @Override
  public String eat(){ return "?"; }
  //------------------------------------------------- swimming
  @Override
  public String swimming(){ return "Can swimming"; }
  //-------------------------------------------------info
  public void info(){
    System.out.println("========== AngleFish ==========");
    System.out.println("color: " + color + "     | Size: " + size);
    System.out.println("sound: " + sound() + " | eat: " + eat());
    System.out.println("swimming: " + swimming() );
    System.out.println("waterGroup: " + waterGroup +" |location: " + location);
  }
}









