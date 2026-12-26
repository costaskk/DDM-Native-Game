using System.Collections.Generic;

// Strike styles for figures whose build does not settle them. Names and effects are in Attacks.cs.
partial class Studio {
    static readonly Dictionary<int,string> originalMoves=new Dictionary<int,string>{
        {2,"spell holy"},{57,"pounce ice"},{246,"crush earth"},{247,"arrow plant"},{248,"crush steel"},{249,"crush storm"},{250,"pounce venom"},{251,"spell water"},
        {252,"crush plant"},{253,"slash fire"},{254,"breath fire"},{277,"spell water"},{279,"thrust earth"},{300,"slash plant"},{301,"spores holy"},{303,"soul plant"},
        {317,"crush fire"},{324,"soul dark"},{122,"claw venom"},{236,"breath fire"},{271,"spell thunder"},{280,"crush fire"},{282,"spell dark"},{285,"slash steel"},
        {304,"spell plasma"},{308,"soul fire"}
    };
}
