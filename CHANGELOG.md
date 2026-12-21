# CHANGELOG

## วิธีนับเลขเวอร์ชัน (x.y.z)

- **ตัวท้าย (z):** แก้บั๊ก หรือปรับนิดเดียวที่ใช้งานเหมือนเดิม เช่น ขยับตำแหน่ง เปลี่ยนคำ แก้สี
- **ตัวกลาง (y):** มีของใหม่ที่ผู้ใช้ต้องรู้ถึงจะใช้ได้ เช่น แถบตั้งค่าใหม่ เกมใหม่ ตัวเลือกใหม่ (ตัวท้ายกลับเป็น 0)
- **ตัวหน้า (x):** อยู่ที่ 0 ไปเรื่อยๆ แม้แจกบน GitHub แล้ว จะเป็น 1.0.0 เมื่อเจ้าของโปรเจคบอกว่าพร้อมเท่านั้น
- ขยับครั้งเดียวต่อรอบที่ลงโปรแกรมจริง ถ้ารอบนั้นมีทั้งเล็กและใหญ่ ให้ยึดอันใหญ่สุด
- เลขอยู่ที่ `AssemblyVersion` ใน `src/App.cs` (หน้า General โชว์ 3 ตัวแรก)

## 0.26.0
- The program file is now GameCounting.exe (was DeathCount.exe) and its data lives in %APPDATA%\GameCounting. The first time it opens, it copies the old %APPDATA%\DeathCount folder over, so every count stays; the old folder is left as it was, as a backup

## 0.25.24
- Program icon: two antennas tilted out in a V on top (like an old TV); the body moves down a little to make room

## 0.25.23
- Program icon: no antenna; the handheld sits at the very top with a small neck stacked under it, like a monitor

## 0.25.22
- Program icon: the screen now shows a plain + at the top left and a plain - at the bottom right (in place of the four face buttons)

## 0.25.21
- Program icon: no dark tile or speed lines behind it any more; the handheld fills the whole icon with a dark outline, the white border round the screen is a little thicker, and the face buttons are slightly rounded squares

## 0.25.20
- Program icon: the d-pad in the screen is now four face buttons in a diamond (soft shadow and a small shine on big sizes, sharp pixel dots on small sizes)

## 0.25.19
- Program icon: the screen fills the handheld inside a white border, with only a game d-pad (arrows, a dip in the middle, a soft shadow) in the screen
- Small icon sizes (48 px and below) are drawn on whole pixels with a bigger body and d-pad, so they stay sharp on the taskbar

## 0.25.18
- Program icon: screen on top with the d-pad and four buttons below; the handheld is 76% of the icon wide and 62% tall

## 0.25.17
- Program icon: the handheld is 80% of the icon wide (was 90%) and shows only the d-pad and four buttons, centred beside the screen

## 0.25.16
- Program icon: back to the 0.25.13 layout (screen in the middle, d-pad left, four buttons right), 50% of the icon tall, and the handheld is now a rectangle with small rounded corners

## 0.25.15
- Program icon: the screen moves to the top of the handheld and the d-pad, four buttons and two small middle buttons move to the bottom

## 0.25.14
- Program icon: the handheld game console is taller (60% of the icon instead of 46%); the buttons keep their size so they do not touch the edge

## 0.25.13
- Program icon: the handheld game console is bigger (90% of the icon wide instead of 80%)

## 0.25.12
- Program icon: the antenna is half as tall, and the console sits a little higher

## 0.25.11
- Program icon: the handheld game console is now wide (screen in the middle, d-pad left, four buttons right) with an antenna on the top right

## 0.25.10
- Program icon: the game pad becomes an upright handheld game console with a blue screen; the speed lines stay behind it

## 0.25.9
- Program icon: the counter box is gone; speed lines burst out behind the game pad, the pad has a blue touch pad on top and two sticks again

## 0.25.8
- Program name is now Game Counting (window title, start page, messages); the Death Count counting kind, the exe name and the data folder stay the same

## 0.25.7
- Program icon: the one-digit counter box is wider and a little bigger; the d-pad and buttons move a little outwards

## 0.25.6
- Program icon: the counter box shows one digit (0), and the d-pad and four buttons show again on both sides of it

## 0.25.5
- Program icon: the 00 counter box is a little smaller and sits a little lower, so more of the game pad shows

## 0.25.4
- Program icon: the counter box shows two big digits (00) instead of three, and the box is bigger

## 0.25.3
- Program icon: a big 000 counter box laid across a big game pad, the pad sits behind it

## 0.25.2
- Program icon: bigger game pad with a one-digit counter box (0) tucked between its grips instead of the 000 box on top

## 0.25.1
- Program icon: smaller game pad and a bigger 000 counter box

## 0.25.0
- New program icon for Game Counter: a game pad with a 000 counter box on top, joined by a straight neck (no more skull); same icon in the taskbar, window and app

## 0.24.0
- The pretend update is gone: no more test update in General, and no update shows until the real updater (GitHub Releases) is built; the update box stays ready for it
- New file layout for GitHub: packs/ (was games/), src/ui, src/web, src/assets, docs/, tools/, and a LICENSE (MIT)

## 0.23.2
- Words: Not installed is Not Installed, Not downloaded is Require Assets, Click to download is Download Assets

## 0.23.1
- Left click on the number box: a tick shows the counting in use again; the number follows the real count
- No texts pop up any more when the mouse rests on a button or a place
- The game list (Choose a game) is wider, from 300 to 380, so long names fit; the window is 80 wider

## 0.23.0
- A finished download opens its card only while a game card is open; on the first page nothing opens
- The sort button sorts the banners of Game Counter too
- A download on the banner page scrolls to the new banner and lights it up once
- Letting a game go slides the card out to the right (back), not always the same way
- Switching from game to game slides the card up or down, the way the list goes
- Right click on the count box: buttons with an icon and a word: Reset Today, Reset All, Remove (red)
- Sort right-click list: no check mark; the order in use has a filled mark and a bright name; counts show 4321 / 1234
- Sort button: a faint frame only under the mouse or while pressed, none left after a click
- Left click on the count box: the real count boxes to switch between; Playtime and Day Count say Soon

## 0.22.1
- Right-click menu: opening Counting no longer makes the whole menu jump up near the bottom of the screen; the Counting box is its own popup beside the Counting row, opening down, or up when the screen ends (and to the left when there is no room at the right)

## 0.22.0
- Download bar: shortest time is now 0.1 s
- After an update restart, no "updated" line (the version number shows it)
- Update box is 240 wide; the version keeps room for vAA.BB.CC; file name and size on two lines
- A finished download opens that game's card (or adds its banner on the banner page)
- Clicking a game with a theme but no counting opens the game menu; only + adds a counting
- Count box: left click = switch counting, right click = manage (reset today, reset all, remove Death Count)

## 0.21.1
- Sort: counts show 321 / 123; the right-click list has the mark of each order and clearer names
- Download: a real progress bar over the row (empty track, steady fill, %), no scan look
- Side-by-side cards: the number with the word under it, and the Coming soon plate, sit at the bottom in the same place
- Reset all counts is red again; Remove download is dark red
- Update: the box unfolds from the left and the arrow drops in (no flash); while it works the round arrow turns, the box shows the file and its size, and Restarting is in the wider button

## 0.21.0
- Side-by-side layout: new tall cards (Iron Relic style, drawn with code) that fill the whole space
- Game card: no trash button (the trash stays only on the list banners)
- Download: the whole game row fills like a bar
- Sort button: label under the icon (A-Z / Z-A, 9-1 / 1-9, NEW / OLD)

## 0.20.0
- ปุ่ม Sort กลับมามีไอคอนเรียงเดิม และมีสัญลักษณ์เล็กข้างๆ บอกว่ากำลังเรียงแบบไหน คลิกขวาที่ปุ่มเพื่อเลือกจากรายการได้
- เพิ่มการเรียง `วันที่ออก เก่าไปใหม่` และเปลี่ยนชื่อเป็น `จำนวน มากไปน้อย / น้อยไปมาก`
- แก้การชี้ที่เกมแล้วสีค้าง และเพิ่มกรอบกับพื้นจางๆ บอกแถวที่ชี้อยู่
- ปุ่ม + ของเกมที่โหลดธีมแล้วแต่ยังไม่นับอะไร ขึ้นให้เห็นตลอด
- โหลดธีมแล้วได้ระบบการนับที่มีให้ทันที (ตอนนี้ Death Count)
- เมนู Counting เปิดเมื่อชี้ ไม่ต้องคลิก และปุ่มรีเซ็ตเป็นสีตัวอักษรปกติ

## 0.19.0
- หน้าเลือกการนับเป็นการ์ดแบบ Iron Relic: Death Count, Playtime, Day Count
- เปลี่ยนหน้าแบบเลื่อน: เข้าไปเลื่อนจากขวา กดย้อนกลับเลื่อนจากซ้าย (เอา animation เล็กๆ เดิมออกหมด)
- กล่องอัปเดตตอนขึ้นมาใหม่: ลอยขึ้น มีแสงวิ่งผ่าน ไอคอนเด้ง
- ปุ่ม Sort กดวนเปลี่ยนการเรียง ไอคอนเปลี่ยนตามแบบที่เลือก
- เกมที่ไม่ได้ลง: ชี้แล้วทั้งแถวเป็นสีฟ้า บอก "คลิกเพื่อดาวน์โหลด" ตอนโหลดมี animation อย่างน้อย 0.1 วิ
- DLC ไม่มีปุ่มโหลดของตัวเอง กดที่ DLC หรือเกมหลักก็โหลดทั้งเกมพร้อม DLC

## 0.18.1
- เอาข้อความลอยด้านล่างของ Game Counter ออกทั้งระบบ (รอหาที่ใหม่ให้แต่ละข้อความ)

## 0.18.0
- ชี้ที่เกมที่ยังไม่ได้ลง: ไอคอนดาวน์โหลดขึ้นจางๆ ซ้อนบนโลโก้เกมแทนปุ่ม
- ปุ่มถังขยะบนแบนเนอร์ไม่ถามแล้ว แบนเนอร์จะยุบลงแล้วหายไป (ยอดเดิมยังเก็บไว้)
- เพิ่มการเคลื่อนไหวเล็กๆ: เปลี่ยนหน้า, หน้าต่างถาม, ข้อความแจ้ง, กล่องอัปเดต
- ปุ่มอัปเดตมีไอคอนทุกสถานะ: อัปเดต = ลูกศรลงถาด, กำลังโหลด = ลูกศรขยับลง, รีสตาร์ท = ลูกศรวนหมุน, ลองใหม่ = ลูกศรวนกลับ

## 0.17.1

- หน้าต่างเลิกโหลด: เขียนคำใหม่ให้สั้นลง
- ชี้เกมที่ยังไม่ได้ลงเครื่อง: ขึ้นปุ่ม Download ตรงช่องตัวเลข และรูปเกมสว่างขึ้น แทนช่องที่ทับทั้งแถว
- กดโหลดแล้วเสร็จทันทีเมื่อโหลดครบ ไม่มีเวลาขั้นต่ำ
- ปุ่มถังขยะบน banner และบนการ์ด ถามยืนยันก่อนเอาเกมออกจาก Death Count

## 0.17.0

- ปุ่ม Update ตอนกำลังอัปเดต: ไม่มีแถบแล้ว ตัวเลข % วิ่งอยู่ในปุ่มพร้อมไอคอนหมุน ครบ 100% แล้วปุ่มเป็นไอคอนรีสตาร์ทหมุน ข้างๆ เขียน Restarting…
- คลิกขวาที่เกม เรียงเป็น Rename, Counting ›, Remove download (หรือ Delete game สำหรับเกมที่สร้างเอง) ปุ่มรีเซ็ตยอดวันนี้และรีเซ็ตทั้งหมดย้ายไปอยู่ท้ายกล่อง Counting (กดได้เมื่อมียอดให้รีเซ็ต)
- Remove download มีช่องติ๊ก "ลบข้อมูลทั้งหมดของเกมนี้ด้วย" ติ๊กแล้วขึ้นคำเตือนสีแดง และปุ่มเปลี่ยนเป็น "ลบทั้งหมด" จะลบยอดตาย ยอดรายวัน การตั้งค่าการนับ และชื่อที่ตั้งเอง ของเกมนั้นรวม DLC แบบกู้คืนไม่ได้ ถ้าไม่ติ๊ก ยอดยังเก็บไว้เหมือนเดิม

## 0.16.4

- กด Update แล้วโปรแกรมยังไม่ปิด กล่องอัปเดตขึ้น "Updating… %" พร้อมแถบเต็มกล่อง ครบ 100% แล้วขึ้น "Restarting…" จึงปิดและเปิดใหม่เอง (ขนาดกล่องเท่าเดิม)
- หน้า OBS หยุดถามหาโปรแกรมเลยตอนที่ Browser Source ซ่อนอยู่ใน OBS (ไม่อยู่ในฉากที่แสดง) กลับมาแสดงเมื่อไรค่อยถามต่อ

## 0.16.3

- ช่อง Download เต็มแถว (Available games) กลับมาเป็นแบบแรก คำอยู่ตรงกลาง ตัวใหญ่ขึ้น แต่โปร่งพอให้เห็นชื่อเกมข้างใต้
- หน้า OBS วาดใหม่เฉพาะตอนตัวเลขหรือการตั้งค่าเปลี่ยน (เดิมวาดใหม่ทั้งหน้า 4 ครั้งต่อวินาทีตลอดเวลา) และตอนปิดโปรแกรมจะถามแค่ทุก 3 วินาที ช่วยลด CPU/RAM ใน OBS

## 0.16.2

- เกมที่อยู่บนเครื่องแต่ยังไม่โหลด กลับมาใช้ปุ่มโหลด ⬇ ในช่องป้าย (ชี้แล้วสว่างขึ้น) ชื่อเกมสว่างกว่าเดิม และเขียน "Not downloaded" สีฟ้าอ่อน แต่ยังเบากว่าเกมที่โหลดแล้ว
- ช่อง Download เต็มแถว (เฉพาะเกมใน Available games) เป็นแบบโปร่ง เห็นเกมข้างใต้ คำว่า Download อยู่ทางขวา

## 0.16.1

- กลุ่ม "Not on this computer" เปลี่ยนชื่อเป็น "Available games"
- กล่องอัปเดต: "Update ready" เป็น "New version released" ปุ่ม Restart เป็น Update (กล่องกว้างขึ้นให้พอดีคำ)
- เลิกใช้กล่อง ⬇ ในแถว: เอาเมาส์ชี้เกมที่ยังไม่โหลด ทั้งแถวกลายเป็นช่อง "Download" กดแล้วแถบโหลดวิ่งเต็มแถว
- เกมที่อยู่บนเครื่องแต่ยังไม่โหลด เป็นสีจางและเขียนว่า "Not downloaded"
- หน้าเพิ่มเกมใช้แบบเดียวกัน

## 0.16.0

- ทุกเกมในตัวต้องกดโหลดธีมก่อนใช้ (รวมเกมที่เคยนับแล้ว) ยอดนับเดิมยังอยู่ครบ
- ช่องป้ายของเกมที่ยังไม่โหลดเป็นกล่อง ⬇ คลิกแล้วมีแอนิเมชันโหลด (ตอนนี้จำลอง 1.5 วิ จนกว่าจะมี repo บน GitHub)
- คลิกขวาเกมที่ยังไม่โหลด ขึ้นแค่ "ดาวน์โหลด"
- คลิกขวาเกมที่โหลดแล้ว (และแบนเนอร์) มี "เลิกโหลด" สีแดงท้ายเมนู มีถามยืนยัน ยอดนับไม่หาย
- เกมที่ยังไม่โหลดไม่ขึ้นหน้า Death Count และไม่นับอัตโนมัติ
- เปลี่ยนคำ: กลุ่ม "ไม่อยู่บนเครื่อง" และ "ไม่ได้ลงเกมในเครื่อง" กันสับสนกับคำว่าโหลด
- เกมที่สร้างเองไม่ต้องโหลด

## 0.15.1

- คลิกขวาที่ส่วนอื่นของแถวเกม กลับมามีแถว "ระบบการนับ" (ชี้ค้างแล้วกล่องเปิด) เหมือนเดิม; คลิกขวาที่ป้ายจำนวนยังขึ้นแค่กล่องระบบการนับ
- ไอคอนถังขยะในกล่องระบบการนับ ขึ้นตลอด ไม่ต้องเอาเมาส์ชี้

## 0.15.0

- รายการเกมฝั่งซ้าย (และหน้าเพิ่มเกม) แบ่งเป็น "อยู่บนเครื่อง" (เกมที่ลงไว้ + เกมที่สร้างเอง) กับ "ยังไม่ได้โหลด" แทนการแบ่งตามเกมที่รองรับ
- ปุ่มเอาระบบการนับออก (ในกล่องระบบการนับ และบนแบนเนอร์หน้าแรก) เปลี่ยนจาก × เป็นไอคอนถังขยะ
- คลิกขวาที่ป้ายจำนวน (หรือช่อง + ของเกมที่ยังไม่นับ) = เปิดแค่กล่องระบบการนับ; คลิกขวาที่ส่วนอื่นของแถว = เมนูปกติ (ไม่มีแถวระบบการนับ); แบนเนอร์หน้าแรกยังมีแถวระบบการนับเหมือนเดิม

## 0.14.0

- คลิกขวาที่เกม: มีแถว "ระบบการนับ" อยู่บนสุด เอาเมาส์ชี้ค้างแล้วกล่องระบบการนับจะเปิดออกทางขวา เหมือนเมนูย่อย (กดหรือกดลูกศรขวาก็เปิดได้) ชี้แถวอื่นแล้วกล่องปิด
- Time / Day ในกล่องระบบการนับ เป็นช่องเส้นประเขียนว่า "เร็วๆ นี้"
- สีในเมนูคลิกขวา: รีเซ็ตยอดวันนี้ = สีเหลืองอำพัน, รีเซ็ตยอดทั้งหมด = สีแดงอ่อน, ลบเกม = สีแดง
- หน้าแรกชื่อแถบเป็น "Game Counter" (หน้า Death Count ยังเป็น Death Count)
- แบบแนวตั้งในหน้าแรก กล่อง 3 กล่องขยายเต็มพื้นที่ลงมาถึงเลขเวอร์ชัน
- ทดสอบอัปเดต (ชั่วคราว): ขึ้น "มีอัปเดตพร้อมแล้ว" ทุกครั้งที่เปิดโปรแกรม หลังรีสตาร์ตแล้วขึ้นว่าอัปเดตเสร็จ 8 วินาที แล้วมีอัปเดตถัดไปขึ้นมาอีก กดลองได้เรื่อยๆ

## 0.13.0

- คลิกขวาที่เกม: ระบบการนับย้ายไปอยู่ในกล่องข้างขวาของเมนู เป็นป้ายจริงพร้อมยอดจริง (Death) ถ้ายังไม่มีเป็นกล่อง + เส้นประ กดแล้วโหลดตรงนั้นเลย มีแถบโหลดกับวงหมุนในกล่อง ไม่มีข้อความลอย
- เอาออกได้จากกล่องเดียวกัน (ปุ่ม × ข้างป้าย) ยอดเดิมยังเก็บไว้
- เอาเกมออกจาก Death Count ได้จากแบนเนอร์ในหน้า Death Count (× มุมขวาบน) และจาก Card (ปุ่มถังขยะมุมขวาล่าง) ทั้งสองขึ้นตอนเอาเมาส์ชี้ แบนเนอร์ที่แยกออกไป (OBS/บนจอ) ไม่เปลี่ยน
- Time / Day ยังเป็นกล่อง + จางๆ กดไม่ได้ (เร็วๆ นี้)

## 0.12.0

- ปุ่ม + ของเกมที่ยังไม่นับ เป็นกล่องจางเส้นประ ขนาดเท่ากล่องตัวเลขจริง
- คลิกขวาที่เกม มีระบบการนับอยู่บนสุด (✓ คือใช้อยู่) กด Death Count ที่มี ✓ เพื่อเอาเกมออก ยอดเดิมยังเก็บไว้ เพิ่มกลับมาก็ได้ยอดเดิม
- หน้าแรกเป็นกล่องสี่เหลี่ยม 3 กล่อง เลือกแนวนอนหรือแนวตั้งได้ที่ ตั้งค่า > General > การจัดหน้าระบบการนับ
- ปุ่มอัปเดต (ชั่วคราว ไว้ลองระบบ ยังไม่โหลดจริง) อยู่ข้างเลขเวอร์ชันมุมขวาล่าง: มีอัปเดตพร้อมแล้ว / อัปเดตไม่สำเร็จ / อัปเดตแล้ว เลือกสถานะได้ที่ ตั้งค่า > General > ทดสอบอัปเดต

## 0.11.0

- หน้าแรกฝั่งขวาเป็น "เลือกสิ่งที่จะนับ": Death Count (บอกจำนวนเกม), Time และ Day (เร็วๆ นี้) เลขเวอร์ชันอยู่มุมขวาล่าง
- หน้า Death Count โชว์แบนเนอร์เฉพาะเกมที่นับตาย และมีช่อง "+ เพิ่มเกม" ท้ายรายการ กดแล้วเลือกเกมจากรายการ (ค้นหาได้ เกมที่เพิ่มแล้วจะจางพร้อม ✓)
- รายการเกมฝั่งซ้าย: เกมที่ยังไม่นับจะไม่มีกล่องตัวเลข เอาเมาส์ชี้แล้วมีปุ่ม + กดแล้วเลือก Death Count ได้ทันที (Time / Day ยังกดไม่ได้)
- ย้อนกลับ: หน้าเกม → หน้า Death Count → หน้าแรก (ปุ่มกลับหรือ Esc)
- ข้อมูลเดิม: เกมที่เคยนับ, เกมที่สร้างเอง และเกมที่เลือกอยู่ ถูกใส่ใน Death Count ให้อัตโนมัติ ยอดไม่เปลี่ยน

## 0.10.1

- ตอนเปิดทิ้งไว้แทบไม่กิน CPU (จากประมาณ 3–4.6% ของ 1 คอร์ เหลือ 0%) ไม่มีการเช็กเกมทุกวินาทีแล้ว Windows จะบอกเองเมื่อหน้าต่างเกมขึ้นมาข้างหน้า
- แก้บั๊ก: Numpad + / − และ F9 ไม่แย่งปุ่มจากโปรแกรมอื่นแล้ว ปุ่มที่ไม่มี Ctrl/Alt จะนับเฉพาะตอนหน้าต่างเกมอยู่ข้างหน้า ส่วนปุ่มที่มี Ctrl/Alt ใช้ได้ทุกที่เหมือนเดิม

## 0.10.0

- แถบตั้งค่าใหม่: General · Banner · Stream · Hotkeys
- General: จัดเป็นกลุ่ม PREFERENCES, AUTO COUNT, ABOUT ไม่มีสวิตช์ ใช้ช่องเลือกที่มี Off แทน และมี Made by Gelatin
- Pin to bottom right: เลือกได้ Off, จอที่มีเมาส์อยู่, หรือ Display n พร้อมชื่อรุ่นจอและขนาดจอ
- On game launch: Off, Ask first, Always
- Stream (ใหม่): แสดงแบนเนอร์บนจอเกม, ลิงก์ OBS, ขนาดใน OBS และคำแนะนำ
- Banner: ปุ่มเปิดปิด 4 อัน (ปิดได้หมด), ความทึบแบนเนอร์ 0–100% พิมพ์ % เองได้ ตัวเลขการตายไม่จางตาม
- รายการเกม: แถว DLC กางได้, ปุ่มเรียง 5 แบบ, เกมที่โหลดไว้ขึ้นก่อนเสมอ
- เพิ่ม 8 เกม พร้อมธีมของแต่ละเกม
- แก้บั๊ก: เส้นทองของ Elden Ring โผล่ใต้เกมอื่น และบรรทัด "วันนี้" ไม่ซ่อนตามปุ่ม

## 0.9.1

- นับการตายของ Elden Ring จากภาพหน้าจอ

## 0.9.0

- ข้อมูลเกมแยกเป็น `games/<เกม>/game.json`
- ดึงโลโก้และไอคอนเกมจาก Steam
