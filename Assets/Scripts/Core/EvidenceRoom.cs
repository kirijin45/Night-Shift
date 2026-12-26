using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 Transform keyPiece;
 Renderer[] indicators=new Renderer[3];
 readonly string[] places={"Комната персонала","Склад","Остановка","Лесной дом","Схема подвала","Договор № 14"};
 void Exhibit(string mesh,string label,Vector3 p,System.Action inspect){
 var stand=Prop(label,p.x,p.y-.52f,p.z,.59f,.9f,.435f,"334041",inspect);
 var t=Model(mesh,null,p-Vector3.up*.034f);
 t.localRotation=Quaternion.Euler(-19,0,0)*t.localRotation;
 var target=Block(label,p,new(.59f,.27f,.44f),"242526");target.GetComponent<Renderer>().enabled=false;Bind(target,()=>label,inspect);
 if(mesh=="RelayKey")keyPiece=t;
 }
 void ReadNote(int i){
 d.docs[i]=true;letter=places[i]+"     /     "+(i+1).ToString("00")+"\n\n"+docs[i];
 if(i==1&&StoryNight(3)&&S.begun&&!S.closed[2]){
 if(S.missing>=0){
 int id=S.missing,gap=FirstGap(id);
 if(gap>=0){d.facingExpiry[Slot(id,gap)]=S.expiry;Recount(id);letter+="\n\nТовар вернулся на полку.";}
 else{d.bank+=goods[id].cost;letter+="\n\nСекция полна. Магазину вернули закупочную стоимость.";}
 S.missing=-1;
 }
 CompleteArc(3);
 }
 Show("Документ");ReadAloud("doc"+i);
 }
 void Tape(){
 S.taped=true;Tone(341,.27f,.41f,P);
 letter="КАССЕТА  14 / Б    •    1987\n\n«Вера, Роман, Лида. Я записал их, чтобы не забыть. Вчера мне дали трубку и форму управляющего. Пока не подпишется другой, я отсюда не выйду. Илья».";
 if(d.night>=13)letter+="\n\nСравните с договором в подвале. Позвоните до 04:00.";
 Show("Документ");ReadAloud("tape",3);
 }
 void Cabinet(){
 var box=Prop("Реле старой линии",-4,-9,18,1,2,.48f,"293237",()=>Show("Реле"));
 Model("RelayPanel",null,new(-4,-8.86f,17.73f),180);
 for(int i=0;i<3;i++)indicators[i]=Block("Линия",new(-4.25f+i*.25f,-8.105f,17.74f),new(.106f,.05f,.04f),"+e74925").GetComponent<Renderer>();
 }
 void RefreshRelays(){
 for(int i=0;i<3;i++)if(indicators[i])indicators[i].sharedMaterial=Paint(d.source||i<S.relay?"+65efbb":"+e74925");
 }
 void ThrowRelay(int n){
 if(d.source||!d.key||!d.docs[4])return;
 bool ok=new[]{2,0,1}[S.relay]==n;
 S.relay=ok?S.relay+1:0;Tone(ok?490+S.relay*90:77,.23f,.58f,P);
 if(!ok)d.fear=Mathf.Min(99,d.fear+7);
 if(S.relay==3)d.source=true;
 RefreshRelays();
 }
 void ReleaseNames(){if(d.source&&d.key&&Evidence==6){S.freed=true;Voice("names"+Hero);AppendLine("vera",4);AppendLine("roman",4);AppendLine("lida",4);Tone(912,.7f,.45f,P);}}
 void RelayPanel(){
 L("СТАРАЯ ЛИНИЯ    /    "+S.relay+" ИЗ 3",300,156,650,23,"f9b359");
 L(!d.key?"Нет ключа. Пройдите мимо остановки к дому в лесу.":!d.docs[4]?"Нужна схема. Проверьте стол между двумя перегородками подвала.":d.source?"Слышны три голоса. Для каждого нужна запись из журнала.":"На схеме написано «рейс 312». Считайте слева направо. Ошибка сбрасывает реле и усиливает страх.",301,215,652,21);
 for(int i=0;i<3;i++){
 RectFill(302+i*225,342,207,5,i<S.relay||d.source?"70dcb8":"c05935");
 if(B("Реле   0"+(i+1),302+i*225,362,207,65))ThrowRelay(i);
 }
 if(d.source&&Evidence==6&&!S.freed&&B("Назвать имена и открыть выход",302,454,657))ReleaseNames();
 L(S.freed?"Вера, Роман и Лида ждут рассвета у дверей.":$"Документы    {Evidence} / 6",302,545,659,19,"8dd8bc");
 }

}
