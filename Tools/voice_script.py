from pathlib import Path
import json,re
def get(file):
 return next(Path("Assets/Scripts").rglob(file+".cs")).read_text(encoding="utf-8-sig")
def lines(file,name):
 body=get(file).split('string[] '+name+'={',1)[1].split('};',1)[0]
 return re.findall('"([^"]+)"',body)
def spoken(s):
 s=s.split(' • ')[-1].replace('\\n',' ').replace('«','').replace('»','')
 for a,b in [('03:33','три тридцать три'),('04:00','четырёх утра'),('06:00','шесть утра'),('06:01','шесть ноль одна'),('22:00','десять вечера'),('CAM 03','третью камеру'),('3314','тридцать три, четырнадцать'),('0333','ноль, три, три, три'),('14 / Б','четырнадцать бэ'),('№ 14','номер четырнадцать'),('И. Ветров','Илья Ветров'),('1987 года','тысяча девятьсот восемьдесят седьмого года'),('312','три, один, два'),('30 секунд','тридцать секунд'),('10 секунд','десяти секунд'),('02 до 05','двух до пяти утра'),('букву В','букву вэ')]:
  s=s.replace(a,b)
 return s
rows=[]
def say(key,t,sex='p',rate=0,pitch=1):
 rows.append(dict(key=key,text=spoken(t),sex=sex,rate=rate,pitch=pitch))
def hero(k,t):
 say(k+'p',t,'p',1,1.08);say(k+'i',t,'i',1,.98)
for i,s in enumerate(lines('StoryCalls','conversations')):
 a=s.split('|')
 for j,t in enumerate(a):
  key=f'c{i}_{j}'
  if j in (1,2):hero(key,t)
  else:say(key,t,'p',0,.93)
for j,t in enumerate(re.findall(r'lines\[\d\]="([^"]+)"',get('StoryCalls'))):say('unseen'+str(j),t,'p',0,.93)
for i,t in enumerate(lines('StoryCalls','radioText')):
 say('mid'+str(i),t,'p' if i in (6,7,9,12) else 'i',-1 if i in (7,8) else 0,.85 if i==7 else .96)
for file,name,prefix,cast in [('HorrorEventManager','docs','doc','ppipip'),('HorrorEventManager','rules','rule','p'*12),('EndingManager','after','end','i'*5),('OfficeApps','mailText','mail','pip pi'.replace(' ',''))]:
 for i,t in enumerate(lines(file,name)):say(prefix+str(i),t,cast[i],0,.95 if cast[i]=='p' else 1)
for i,t in enumerate(lines('CustomerAI','lines')):
 sex='piipipppip'[i] if i!=2 else 'p'
 rate=[0,2,0,1,1,-1,2,0,-1,-2][i]
 pitch=[.98,1.07,1.06,.91,.94,.87,1.09,1,.85,.82][i]
 for tag,line in [('npc',t),('cash','Наличными, пожалуйста.'),('card','Картой.'),('bye',['Всего хорошего.','Побежала, спасибо!','Удачной смены.','Наконец-то.','Точно ничего не забыла?','Спокойной ночи.','Всё, я пошёл.','До завтра.','Вы тоже улыбаетесь.','Меня здесь не было.'][i])]:say(tag+str(i),line,sex,rate,pitch)
for key,t,sex,rate,pitch in [
 ('tape',get('EvidenceRoom').split('«')[1].split('»')[0],'p',0,1.04),
 ('missing','Продайте мне вчерашнюю смену. Она в чёрной упаковке.','p',-2,.89),
 ('yesterday','Вчерашнюю смену, пожалуйста.','p',-1,.89),
 ('future','Серия две тысячи сорок девятого года.','p',-1,.89),
 ('lost','Сколько стоит вчерашняя смена?','p',-1,.89),
 ('decline','Тогда давайте наличными.','p',0,1),
 ('forest','Я всё ещё жду свой автобус.','p',-2,.84),
 ('vent','Тише. Я слышу тебя.','i',-2,.74),
 ('doll','Не оборачивайся.','i',-1,.85),
 ('smile','Посмотри на меня.','i',-2,.83),
 ('faceless','Верни мне лицо.','p',-2,.80),
 ('vera','Я Вера. Дверь открыта.','i',0,.96),
 ('roman','Лида, я взял твой чемодан.','p',0,1.04),
 ('lida','Смотрите! Уже светает.','i',1,1.09),
 ('plain','Сегодня только торговля.','p',0,.93),
 ('job','За эту работу хорошо платят. Просто соблюдай правила.','p',0,.93),
 ('basement','Спустись вниз. Код ноль, три, три, три.','p',0,.86),
 ('replace','Я Илья. Я хотел только выйти отсюда. Подменишь меня?','p',0,.93),
 ('whisper','Не говори ему своё имя.','i',-2,.9),
 ('tv','Мы закрыты. Пожалуйста, покиньте торговый зал.','p',0,.89),
 ('dj0','Вы слушаете Ночную трассу. Впереди сто километров леса.','i',1,1.01),
 ('dj1','Последний автобус. Следующая остановка — город.','p',1,1.02),
 ('dj2','За рассветом. Тем, кто не спит до утра.','i',0,.92)]:
 say(key,t,sex,rate,pitch)
for k,t in [('double','Сюда. Спускайся за мной.'),('late','А кто тут до меня работал?'),('refuse','Извините, не могу вас обслужить.'),('names','Вера. Роман. Лида. Вы свободны.'),('paper','Минуту, заменю бумагу.'),('thanks','Ваш чек. Спасибо за покупку.')]:hero(k,t)
for i,n in enumerate(['Алексей','Марина','Саша','Женя']):say('page'+str(i),n+', пройдите в подвал. Вас ждут.','i',-1,.93)
for i,t in enumerate(lines('Landline','callsAfterDark')):
 say('nightline'+str(i),t,'i' if i in (0,3,4,6,8,11,12) else 'p',-1,.96)
assert len({r['key'] for r in rows})==len(rows) and len(rows)==235
Path('Tools/Voices.json').write_text(json.dumps(rows,ensure_ascii=False,indent=1),encoding='utf8')
print(len(rows))
