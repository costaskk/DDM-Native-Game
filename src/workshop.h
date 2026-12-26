#pragma once
void ddm_frame(unsigned long long frame);
void ddm_collection();
void ddm_entry(unsigned piece);
void ddm_activate(unsigned state);
unsigned ddm_traits(unsigned piece,unsigned traits);
void ddm_register(unsigned raw);
unsigned ddm_summon(unsigned state,unsigned handler);
unsigned ddm_roll(unsigned level);
void ddm_combat(unsigned state,unsigned attacker,unsigned defender);
