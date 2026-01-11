#include <iostream>
#include <string>
using namespace std;

enum class Color{BLACK, WHITE, GREY, BROWN, DARK_BROWN, BLACK_STRIPES, WHITE_STRIPES};
enum class Size { SMALL, MEDIUM, LARGE, HUGE };
//---------------------------------------------------colorToString
string colorToString(Color c) {
    switch(c) {
        case Color::BLACK: return "BLACK";
        case Color::WHITE: return "WHITE";
        case Color::GREY: return "GREY";
        case Color::BROWN: return "BROWN";
        case Color::DARK_BROWN: return "DARK_BROWN";
        case Color::BLACK_STRIPES: return "BLACK_STRIPES";
        case Color::WHITE_STRIPES: return "WHITE_STRIPES";
        default: return "OTHER";
    }
}
//---------------------------------------------------sizeToString
string sizeToString(Size s) {
    switch(s) {
        case Size::SMALL: return "SMALL";
        case Size::MEDIUM: return "MEDIUM";
        case Size::LARGE: return "LARGE";
        case Size::HUGE: return "HUGE";
        default: return "UNKNOWN";
    }
}
  //-------------------------------------------------abstract class
class Animal {
  //-------------------------------------------------attribute (color:Color , size:Size)
  protected:
    Color color;
    Size size;
  public:
  //-------------------------------------------------contructor
    Animal(Color color, Size size): color(color) , size(size){}
    //-------------------------------------------------sound abstract
    virtual string sound() = 0;
    //-------------------------------------------------eat abstract
    virtual string eat() = 0;
};

  //-------------------------------------------------abstract class และ extends
class Mammalia:public Animal{
  //-------------------------------------------------attribute (numberBabie:int)
  protected:
    int numberBabie;
  //-------------------------------------------------contructor
  public:
    Mammalia(Color color, Size size, int numberBabie): Animal(color, size) , numberBabie(numberBabie){}
  //-------------------------------------------------run abstract
    virtual string run() = 0;
};
  //-------------------------------------------------class extends
class Dog: public Mammalia{
  //-------------------------------------------------attribute (fierce:boolean)
  protected:
  bool fierce;
  //-------------------------------------------------contructor
  public:
  Dog(Color color, Size size, int numberBabie, bool fierce): Mammalia(color, size, numberBabie) , fierce(fierce){}
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
  Dog():Dog(Color::WHITE, Size::LARGE, 6, false){}
  //-------------------------------------------------bark
  virtual string bark(){ return "yes"; }
  //-------------------------------------------------bite
  virtual string bite(){ return "yes"; }
  //-------------------------------------------------sound override
  string sound() override {return "Woof Woof";}
  //-------------------------------------------------eat override
  string eat() override {return "Bones";}
  //-------------------------------------------------run override
  string run() override {return "4 leg";}
  //-------------------------------------------------info
  void virtual info(){
    cout << "========= Dog =========" <<endl;
    cout << "color: "<< colorToString(color) << " size: "<< sizeToString(size) <<endl;
    cout << "sound: "<< sound() << " eat:  "<< eat()  <<endl;
    cout << "run: "<< run() <<endl;
    cout << "bark: "<< bark() << " bite: "<< bite() << "  fierce: "<< fierce <<endl;
  }
};

  //-------------------------------------------------class extends
class ThaiRidgeBack: public Dog{
  //-------------------------------------------------attribute (Origin:str)
  protected:
    string origin;
  public:
  //-------------------------------------------------contructor
    ThaiRidgeBack(Color color, Size size, int numberBabie, bool fierce, string origin): Dog(color, size, numberBabie, fierce) , origin(origin){}
  //-------------------------------------------------contructor แบบมีค่าเริ่มต้น
    ThaiRidgeBack():ThaiRidgeBack(Color::WHITE, Size::LARGE, 6, false, "Thai"){}
  //-------------------------------------------------bark override
    string bark() override { return "yes"; }
  //-------------------------------------------------bite override
    string bite() override { return "yes";}
  //-------------------------------------------------sound override
    string sound() override { return "yes";}
  //-------------------------------------------------eat override
    string eat() override { return "yes";}
  //-------------------------------------------------run override
    string run() override { return "yes";}
  //-------------------------------------------------info
    void info(){
      cout << "========= ThaiRidgeBack =========" <<endl;
      cout << "color: "<< colorToString(color) << " size: "<< sizeToString(size) <<endl;
      cout << "sound: "<< sound() << " eat:  "<< eat()  <<endl;
      cout << "run: "<< run() << " numberBabie: " << numberBabie <<endl;
      cout << "bark: "<< bark() << " bite: "<< bite() << "  fierce: "<< fierce <<endl;
      cout << "origin: "<< origin <<endl;
    }
};

class Aves:public Animal{
  public:
    Aves(Color color , Size size ):Animal(color, size){}
    virtual string fly() = 0;
};

class Bird:public Aves{
  protected:
    string egg;
  public:
    Bird(Color color , Size size ,string egg):Aves(color, size), egg(egg){}
    Bird():Bird(Color::BROWN, Size::MEDIUM,"BirdEgg"){}
    string fly()override {return "pub pub";}
    string eat()override {return "zeed";}
    string sound()override {return "jib jib";}
    //-------------------------------------------------info
    void info(){
      cout << "========= Bird =========" <<endl;
      cout << "color: "<< colorToString(color) << " size: "<< sizeToString(size) <<endl;
      cout << "sound: "<< sound() << " eat:  "<< eat()  <<endl;
      cout << "fly: "<< fly() << " egg: " << egg <<endl;
    }
};

class Hummingbird:public Bird{
  public:
    Hummingbird(Color color , Size size ,string egg):Bird(color, size, egg){}
    Hummingbird():Hummingbird(Color::BROWN, Size::MEDIUM,"HummingbirdEgg"){}
    string fly()override {return "pub pub";}
    string eat()override {return "zeed";}
    string sound()override {return "jib jib";}
    //-------------------------------------------------info
    void info(){
      cout << "========= Hummingbird =========" <<endl;
      cout << "color: "<< colorToString(color) << " size: "<< sizeToString(size) <<endl;
      cout << "sound: "<< sound() << " eat:  "<< eat()  <<endl;
      cout << "fly: "<< fly() << " egg: " << egg <<endl;
    }
};

class Osteicthyes:public Animal{
  public:
    Osteicthyes(Color color, Size size ):Animal(color, size){}
    virtual string swimming() = 0;
};

class Fish:public Osteicthyes{
  protected:
    string waterGroup;
  public:
    Fish(Color color, Size size ,string waterGroup):Osteicthyes(color, size), waterGroup(waterGroup){}
    Fish():Fish(Color::WHITE, Size::SMALL , "FishGroup"){}
    //-------------------------------------------------sound
    string sound() override { return "yes";} 
    //-------------------------------------------------eat
    string eat() override { return "yes";} 
    //-------------------------------------------------swimming
    string swimming() override { return "yes";} 
    //-------------------------------------------------info
    void info(){
      cout << "========= Fish =========" <<endl;
      cout << "color: "<< colorToString(color) << " size: "<< sizeToString(size) <<endl;
      cout << "sound: "<< sound() << " eat:  "<< eat()  <<endl;
      cout << "swimming: "<< swimming() << " waterGroup: " << waterGroup <<endl;
    }
};
  //-------------------------------------------------class extends
class AngleFish: public Fish{
  //-------------------------------------------------attribute (location:str)
  protected:
    string location;
  //-------------------------------------------------contructor
  public:
    AngleFish(Color color, Size size ,string waterGroup,string location):Fish(color, size, waterGroup), location(location){}
    AngleFish():AngleFish(Color::WHITE, Size::SMALL , "AngleFishGroup", "Deep"){}
    //-------------------------------------------------sound
    string sound() override { return "yes";} 
    //-------------------------------------------------eat
    string eat() override { return "yes";} 
    //-------------------------------------------------swimming
    string swimming() override { return "yes";} 
    //-------------------------------------------------info()
    void info(){
      cout << "========= AngleFish =========" <<endl;
      cout << "color: "<< colorToString(color) << " size: "<< sizeToString(size) <<endl;
      cout << "sound: "<< sound() << " eat:  "<< eat()  <<endl;
      cout << "swimming: "<< swimming() << " waterGroup: " << waterGroup <<endl;
      cout << "location: "<< location <<endl;
    }
};

int main() 
{
    Dog c;
    c.info();
    Dog c1(Color::WHITE_STRIPES, Size::HUGE, 2 , true);
    c1.info();
    ThaiRidgeBack td;
    td.info();
    Bird b;
    b.info();
    Hummingbird hm;
    hm.info();
    Fish f;
    f.info();
    AngleFish ag;
    ag.info();
    return 0;
}