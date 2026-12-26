using System;
using System.Collections.Generic;
using System.Linq;

partial class Studio {
    sealed partial class Carving {
        // Original paint schemes for rebuilt sculpts: main, accent and highlight.
        // Theme comes from the card's type and traits. The scheme nearest to the
        // former main colour is always passed over, so no print palette survives.
        static readonly Dictionary<string,string> liveries=new Dictionary<string,string>{
            {"fire","#7A3130,#E0672F,#F6C667 #4A3442,#D9482B,#F2A541 #A34A2C,#4A3540,#FFB35C #7C2F4A,#E98A3C,#FBD38D"},
            {"water","#2F7F8C,#DCE9E2,#E58F65 #4A6FA5,#C9E4DE,#F2C14E #27707D,#8FD3C4,#D96C75 #6C8FB3,#EAF2F5,#3B4A6B"},
            {"plant","#5E8C4A,#D98BA0,#F1E3A4 #7A9A3A,#8C4F6B,#E9C46A #3F7D5A,#E9A3B5,#C8D96F #A4647A,#6F9A54,#F0E0B0"},
            {"undead","#6B6F7E,#5E4668,#A8C686 #665672,#7D8F69,#C9B79C #4C5C66,#8E5B6E,#B9D2B1 #7A6A58,#475260,#B56A5C"},
            {"stone","#8A8378,#5C7A6B,#D0A85C #6F7D86,#A9684A,#C9C2A5 #9A7B62,#4F6272,#D9C79A #66687F,#9BAA7C,#D39C6B"},
            {"metal","#4F7A86,#D08C3F,#CFE3E6 #8C4A4F,#4A5A70,#E3C27A #657A60,#C8B45A,#A8C6CC #6A5C86,#C7D0DA,#E08E5B #B08A4A,#3F6070,#E9E1C6 #48628A,#B65B4B,#D8DCE3"},
            {"dragon","#2E7D78,#E8D6A8,#C96F4A #8A4457,#E5C79C,#4A6C86 #4C5B8F,#D9D2E9,#C58B3C #6E8B5B,#F0E2B6,#7B4B6A #9A623E,#EBD3A7,#2F6B6B #4B5871,#B9C7CF,#B4513F #A0714F,#F1DFC0,#465A86 #5D7F93,#EDE4D0,#9A4B5E"},
            {"scale","#5C7F52,#D8CF9A,#B2593F #4F7F7A,#E0D2A2,#8C5A3C #8A7A3E,#E9D9A6,#4A5E73 #7F5560,#E2CDB0,#4F7F72 #56698C,#DCD5B8,#C7803F"},
            {"beast","#8B6B4A,#D9C2A0,#3F6C6A #6D7684,#D4D8DC,#A8574A #A9793F,#EFE0BE,#5B4A6F #6B5850,#C79A66,#7FA38F #8F7A62,#5E4C40,#4D7FA0 #7C4F3A,#E0B27C,#3E5C4F #93857A,#E8DCCB,#8A3F4C"},
            {"arcane","#3E5C76,#C9A24B,#E6D8C3 #7A4664,#B9C4A7,#E0B04C #2F6F62,#7FB3A4,#F0E6C8 #57487A,#D88C5A,#CFE0E2 #8A4B3C,#47607A,#C9D3B0 #547846,#7A4B73,#E8D28C #7A7F9A,#3A4965,#E3A36C #A2606A,#B7C9D6,#4C6E7A"},
            {"martial","#46607A,#C2893F,#E7DFCB #7A3B3B,#8C9AA6,#E6C36A #4E6B52,#B98F54,#DDE0D0 #5C5470,#C65F47,#E9D9A8 #8B6F3F,#3C5266,#EFE3C2 #2F5D62,#C9764B,#DCD6C4 #6E4A66,#A3B18A,#F0CF7D #5F6C78,#A63D40,#F2E3BC"},
            {"fiend","#6A446E,#B5493E,#D8B26A #4C605A,#9A5B8C,#C9D27A #7A4032,#3A4E5B,#E3B25B #56517A,#7FA88C,#E2C7A0 #7A3649,#C79A5B,#8FB0B5"},
            {"insect","#4A6B3C,#C9842F,#E6D9A0 #445A7A,#A8B545,#E58A57 #7A4A2B,#2F5F58,#E9C35A #6A4770,#5FA08A,#F0D28A"}
        };
        // Names that state a colour or gem keep that promise.
        static readonly Dictionary<int,string> named=new Dictionary<int,string>{
            {96,"#5E9A86,#F0E2C0,#D9824A"},{113,"#7C6A3E,#E6D8AE,#3F6670"},{146,"#4C7A9E,#EDE6D0,#8A4E8E"},{182,"#6A5C72,#C9BFA6,#8FA86A"},{289,"#3F5A4E,#D9C79A,#A8483E"},
            {77,"#8792A3,#46526A,#C99A45"},{66,"#8D8A80,#5C6573,#C2B48F"},{127,"#A08A4C,#5B6F86,#D8C68E"},{140,"#7F8C9C,#A5673F,#D6C08A"},
            {37,"#7A4B52,#2F7F86,#E0B25A"},{139,"#B07A3C,#7C4A34,#4FA5A0"},{170,"#5B4A78,#2F3547,#C8553F"},{331,"#3F6B62,#23303C,#D99A4A"},{274,"#7FA3C4,#EDEFF5,#3E5C8C"},
            {57,"#9BA3B2,#E4E8EE,#4E5C7A"},{150,"#A8433C,#E9DFCB,#4A4E63"},{160,"#46524F,#7A6A9A,#C9D2B0"},{165,"#C9B79A,#3F74B8,#DCE8F2"},
            {221,"#8E6A86,#C22F52,#EADFE6"},{222,"#D3D8E2,#2F5FB3,#8FA9CC"},{223,"#9A7FB5,#5E3F8C,#E3D8EE"},{252,"#B8923C,#5A4668,#E6D6A8"},
            {259,"#B9743A,#F0C878,#3B3F55"},{260,"#6E8F6A,#1F8A5C,#D9CF9E"},{261,"#2F4FA0,#C9D3E6,#D0A04A"},{262,"#8C6A4E,#E09A2F,#EBDCC0"},
            {272,"#453E4E,#9C2F4E,#6E8F4A"},{273,"#3E66A8,#BFD4EE,#7FA05A"},{280,"#A32E3E,#46506A,#E2C79A"},{297,"#4F9A7C,#D8E2CF,#C58B3C"},{316,"#A03A38,#D8B58A,#4A4460"}
        };
        string[] Livery(int id,string former){
            string own;if(named.TryGetValue(id,out own))return own.Split(',');
            string theme=kind==null||kind=="drake"||kind=="wyrm"?"dragon":kind=="worm"||kind=="rex"?"scale":kind=="fish"?"water":kind=="undead"?"undead":
                kind=="golem"||Has2("rock")||Has2("stone")?"stone":Is("robot","machine","tank","idol")?"metal":kind=="insect"?"insect":
                Is("beast","bird")?(Has("reptile")?"scale":"beast"):Is("fiend","imp","giant")?"fiend":Is("knight","hero","fighter","ninja")?"martial":"arcane";
            if(Has2("fire")||Has2("flame"))theme="fire";
            else if(Has2("leaf")||Has2("flower"))theme="plant";
            else if(Has2("water")||Has2("fins")&&kind!="fish"&&kind!="rex")theme="water";
            var set=liveries[theme].Split(' ').Select(q=>q.Split(',')).ToArray();
            var old=Col(former);int best=-1;double far=-1;
            for(int j=0;j<set.Length;j++){
                int k=(id*5+id/14+j)%set.Length;var q=Col(set[k][0]);
                double d=Math.Abs(q.R-old.R)+Math.Abs(q.G-old.G)+Math.Abs(q.B-old.B);
                if(d>150)return set[k];
                if(d>far){far=d;best=k;}
            }
            return set[best];
        }
    }
}
