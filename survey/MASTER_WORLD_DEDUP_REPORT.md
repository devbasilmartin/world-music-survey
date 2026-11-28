# World Master — Dedup Report

How `MASTER_WORLD_FULL_SURVEY_IMPORT.txt` was assembled, and what it left out. Regenerate with `tools/build_masters.py --world`.

## Result

- **4843 tracks** in the world master
- 5115 raw entries across all 107 installments
- 39 navigational headers excluded (prose, not music)
- 233 duplicates collapsed (46 across regions, 187 within a region)

## The rule

Dedup key is **title + artist**, not title alone. Across the whole planet a shared
title is usually two different songs — Gershwin's "Summertime" and Vybz Kartel's
"Summer Time", The Crows' "Gee" and Girls' Generation's "Gee" — and all of those
survive here. What does collapse: the same recording credited two ways ("Pedro Navaja
- Ruben Blades" and "Pedro Navaja - Ruben Blades and Willie Colon"), and a track two
neighbouring regions both legitimately claim. Those are kept once, at their **first
appearance in build order**, so the Caribbean's and Latin America's shared Cuban
repertoire lands under Latin America, which is built first.

Each region master remains complete and standalone — nothing was removed from those.

## Tracks per region contributed

| Region | Entries |
|---|---|
| United States | 1071 |
| Europe | 404 |
| Latin America | 371 |
| Sub-Saharan Africa: West | 256 |
| Sub-Saharan Africa: Southern | 249 |
| Sub-Saharan Africa: Central | 267 |
| Sub-Saharan Africa: East | 228 |
| Sub-Saharan Africa: Sahel | 173 |
| South Asia | 317 |
| East Asia: China | 209 |
| East Asia: Japan | 205 |
| East Asia: Korea | 201 |
| MENA | 255 |
| Southeast Asia | 170 |
| Caribbean | 168 |
| Central Asia & the Caucasus | 160 |
| Oceania / the Pacific | 164 |
| Jewish diaspora | 164 |
| Capstone: Global Fusion | 44 |

## Cross-region duplicates collapsed

| Kept | Region | Dropped | Region | Reason |
|---|---|---|---|---|
| The Silk Road Ensemble (the global collaboration) | Central Asia & the Caucasus | The Silk Road Ensemble (Yo-Yo Ma's global band) | Capstone: Global Fusion | exact |
| Min'yo (the regional folk song of Japan) | East Asia: Japan | Minyo (the regional Korean folk songs) | East Asia: Korea | exact |
| Hava Nagila (Jewish/klezmer traditional) | Europe | Hava Nagila (the global Hebrew celebration song) | Jewish diaspora | exact |
| Son de la Loma - Trio Matamoros | Latin America | Son de la Loma - Trio Matamoros | Caribbean | exact |
| Rumba: Guaguanco (Afro-Cuban) | Latin America | Rumba guaguanco (the flirtation dance-song) | Caribbean | exact |
| Las Alturas de Simpson (first danzon, 1879) - Miguel Failde | Latin America | Las Alturas de Simpson (the first danzon) - Miguel Failde | Caribbean | exact |
| Mambo No. 5 - Perez Prado | Latin America | Mambo No. 5 - Perez Prado | Caribbean | exact |
| La Enganadora (first cha-cha-cha, 1953) - Enrique Jorrin | Latin America | La Enganadora (the first cha-cha-cha) - Enrique Jorrin | Caribbean | exact |
| Que Rico el Mambo - Perez Prado | Latin America | Que Rico El Mambo - Perez Prado | Caribbean | exact |
| Bonito y Sabroso - Beny More | Latin America | Bonito y Sabroso - Beny More | Caribbean | exact |
| Tanga - Machito | Latin America | Tanga - Machito | Caribbean | exact |
| Ojala Que Llueva Cafe - Juan Luis Guerra | Latin America | Ojala Que Llueva Cafe - Juan Luis Guerra | Caribbean | exact |
| Bomba (Afro-Puerto Rican) | Latin America | Bomba (the Afro-Puerto Rican drum-and-dance) | Caribbean | exact |
| Tu Pum Pum - El General | Latin America | Tu Pum Pum - El General | Caribbean | exact |
| Gasolina - Daddy Yankee | Latin America | Gasolina - Daddy Yankee | Caribbean | exact |
| Danza Kuduro - Don Omar | Latin America | Danza Kuduro - Don Omar | Caribbean | exact |
| Titi Me Pregunto - Bad Bunny | Latin America | Titi Me Pregunto - Bad Bunny | Caribbean | exact |
| Yemenite Jewish song (the Mizrahi roots) | MENA | Yemenite Jewish song (the ancient modal tradition) | Jewish diaspora | exact |
| West Meets East - Ravi Shankar & Yehudi Menuhin | South Asia | West Meets East (Shankar & Menuhin) - Ravi Shankar | Capstone: Global Fusion | credit variant |
| Paper Planes - M.I.A. | South Asia | Paper Planes - M.I.A. | Capstone: Global Fusion | exact |
| Sound of Kuduro - Buraka Som Sistema | Sub-Saharan Africa: Central | Sound of Kuduro - Buraka Som Sistema | Capstone: Global Fusion | exact |
| Sheng (Nairobi slang as hip-hop's tongue) | Sub-Saharan Africa: East | Sheng (the ancient mouth-organ, free-reed ancestor) | East Asia: China | exact |
| Talking Timbuktu (the 1994 Grammy album, with Ry Cooder) | Sub-Saharan Africa: Sahel | Talking Timbuktu - Ali Farka Toure & Ry Cooder | Capstone: Global Fusion | credit variant |
| Amadou & Mariam (the blind couple of Bamako) | Sub-Saharan Africa: Sahel | Amadou & Mariam (the Mali blues-pop of Bamako) | Capstone: Global Fusion | exact |
| Ngoma (Zulu drum & war dance) | Sub-Saharan Africa: Southern | Ngoma (East African drum-and-dance) | Sub-Saharan Africa: East | exact |
| John Cena - Sho Madjozi | Sub-Saharan Africa: Southern | John Cena - Sho Madjozi | Sub-Saharan Africa: East | exact |
| Maringa (Sierra Leone palm-wine) | Sub-Saharan Africa: West | Maringa (coastal palm-wine guitar reaches Congo) | Sub-Saharan Africa: Central | exact |
| Ngoni (the Mande lute -- ancestor of the banjo) | Sub-Saharan Africa: West | Ngoni (the Sahelian skin-covered lute) | Sub-Saharan Africa: Sahel | exact |
| Diaraby - Ali Farka Toure | Sub-Saharan Africa: West | Diaraby - Ali Farka Toure | Sub-Saharan Africa: Sahel | exact |
| Ai Du - Ali Farka Toure | Sub-Saharan Africa: West | Ai Du - Ali Farka Toure | Sub-Saharan Africa: Sahel | exact |
| Moussolou - Oumou Sangare | Sub-Saharan Africa: West | Moussolou - Oumou Sangare | Sub-Saharan Africa: Sahel | exact |
| Saa Magni - Oumou Sangare | Sub-Saharan Africa: West | Saa Magni - Oumou Sangare | Sub-Saharan Africa: Sahel | exact |
| Bata drums (Yoruba, for the orisha) | Sub-Saharan Africa: West | Bata drums (the sacred Afro-Cuban drums) | Caribbean | exact |
| 7 Seconds - Youssou N'Dour | Sub-Saharan Africa: West | 7 Seconds - Youssou N'Dour & Neneh Cherry | Capstone: Global Fusion | credit variant |
| Agolo - Angelique Kidjo | Sub-Saharan Africa: West | Agolo - Angelique Kidjo | Capstone: Global Fusion | exact |
| Barbara Allen | United States | Barbara Allen (British Isles traditional) | Europe | exact |
| I Want to Hold Your Hand - The Beatles | United States | I Want to Hold Your Hand - The Beatles | Europe | exact |
| (I Can't Get No) Satisfaction - The Rolling Stones | United States | (I Can't Get No) Satisfaction - The Rolling Stones | Europe | exact |
| You Really Got Me - The Kinks | United States | You Really Got Me - The Kinks | Europe | exact |
| All Along the Watchtower - The Jimi Hendrix Experience | United States | All Along the Watchtower - Jimi Hendrix | Europe | credit variant |
| Quimbara - Celia Cruz and Johnny Pacheco | United States | Quimbara - Celia Cruz | Latin America | credit variant |
| Pedro Navaja - Ruben Blades and Willie Colon | United States | Pedro Navaja - Ruben Blades | Latin America | credit variant |
| El Cantante - Hector Lavoe | United States | El Cantante - Hector Lavoe | Latin America | exact |
| Livin' la Vida Loca - Ricky Martin | United States | Livin' la Vida Loca - Ricky Martin | Latin America | exact |
| Chop Suey! - System of a Down | United States | Chop Suey! - System of a Down | Central Asia & the Caucasus | exact |
| White Christmas - Bing Crosby | United States | White Christmas (Irving Berlin, cross-link) | Jewish diaspora | credit variant |

## Within-region duplicates collapsed

| Kept | Dropped | Region | Reason |
|---|---|---|---|
| Loch Lomond (Scottish traditional) | Loch Lomond (Scottish traditional) | Europe | exact |
| Camptown Races - 2nd South Carolina String Band | Camptown Races (Stephen Foster, 1850) - 2nd South Carolina String Band | United States | exact |
| Oh! Susanna - 2nd South Carolina String Band | Oh! Susanna (Stephen Foster, 1848) - 2nd South Carolina String Band | United States | exact |
| Chester (Let Tyrants Shake Their Iron Rod) | Chester - William Billings | United States | credit variant |
| David's Lamentation | David's Lamentation - William Billings | United States | credit variant |
| Barbara Allen | Barbara Allen - Jean Ritchie | United States | credit variant |
| Wondrous Love - Sacred Harp Singers | Wondrous Love - Sacred Harp Singers | United States | exact |
| Idumea - Sacred Harp Singers | Idumea - Sacred Harp Singers at Liberty Church | United States | credit variant |
| Pretty Saro | Pretty Saro - Iris DeMent | United States | credit variant |
| Cherokee Morning Song | Cherokee Morning Song - Walela | United States | credit variant |
| The Star-Spangled Banner | The Star-Spangled Banner - Fife and Drum Corps | United States | credit variant |
| Simple Gifts | Simple Gifts - Aaron Copland | United States | credit variant |
| My Old Kentucky Home | My Old Kentucky Home - Johnny Cash | United States | credit variant |
| Swing Low, Sweet Chariot - Fisk Jubilee Singers | Swing Low, Sweet Chariot - Fisk Jubilee Singers | United States | exact |
| Wade in the Water - Fisk Jubilee Singers | Wade in the Water - Fisk Jubilee Singers | United States | exact |
| Steal Away - Fisk Jubilee Singers | Steal Away - Fisk Jubilee Singers | United States | exact |
| Maple Leaf Rag - Scott Joplin | Maple Leaf Rag - Scott Joplin | United States | exact |
| The Entertainer - Scott Joplin | The Entertainer - Scott Joplin | United States | exact |
| Cross Road Blues - Robert Johnson | Cross Road Blues - Robert Johnson | United States | exact |
| Hellhound on My Trail - Robert Johnson | Hellhound on My Trail - Robert Johnson | United States | exact |
| Death Letter Blues - Son House | Death Letter Blues - Son House | United States | exact |
| Crazy Blues - Mamie Smith | Crazy Blues - Mamie Smith | United States | exact |
| Downhearted Blues - Bessie Smith | Downhearted Blues - Bessie Smith | United States | exact |
| See See Rider Blues - Ma Rainey | See See Rider Blues - Ma Rainey | United States | exact |
| Livery Stable Blues - Original Dixieland Jass Band | Livery Stable Blues - Original Dixieland Jass Band | United States | exact |
| Dipper Mouth Blues - King Oliver | Dipper Mouth Blues - King Oliver's Creole Jazz Band | United States | credit variant |
| West End Blues - Louis Armstrong | West End Blues - Louis Armstrong and His Hot Five | United States | credit variant |
| Potato Head Blues - Louis Armstrong | Potato Head Blues - Louis Armstrong and His Hot Seven | United States | credit variant |
| Black Bottom Stomp - Jelly Roll Morton | Black Bottom Stomp - Jelly Roll Morton | United States | exact |
| Singin' the Blues - Frankie Trumbauer and Bix Beiderbecke | Singin' the Blues - Frankie Trumbauer and Bix Beiderbecke | United States | exact |
| It Don't Mean a Thing (If It Ain't Got That Swing) - Duke Ellington | It Don't Mean a Thing (If It Ain't Got That Swing) - Duke Ellington | United States | exact |
| Sing, Sing, Sing - Benny Goodman | Sing, Sing, Sing - Benny Goodman | United States | exact |
| One O'Clock Jump - Count Basie | One O'Clock Jump - Count Basie | United States | exact |
| Sing, Sing, Sing - Benny Goodman | Sing, Sing, Sing (with a Swing) - Benny Goodman | United States | exact |
| Nature Boy - Nat King Cole | Nature Boy - Nat King Cole | United States | exact |
| Move On Up a Little Higher - Mahalia Jackson | Move On Up a Little Higher - Mahalia Jackson | United States | exact |
| This Train - Sister Rosetta Tharpe | This Train - Sister Rosetta Tharpe | United States | exact |
| Wildwood Flower - The Carter Family | Wildwood Flower - The Carter Family | United States | exact |
| Keep On the Sunny Side - The Carter Family | Keep on the Sunny Side - The Carter Family | United States | exact |
| Blue Moon of Kentucky - Bill Monroe | Blue Moon of Kentucky - Bill Monroe | United States | exact |
| Your Cheatin' Heart - Hank Williams | Your Cheatin' Heart - Hank Williams | United States | exact |
| I'm So Lonesome I Could Cry - Hank Williams | I'm So Lonesome I Could Cry - Hank Williams | United States | exact |
| Lovesick Blues - Hank Williams | Lovesick Blues - Hank Williams | United States | exact |
| I Walk the Line - Johnny Cash | I Walk the Line - Johnny Cash | United States | exact |
| Crazy - Patsy Cline | Crazy - Patsy Cline | United States | exact |
| This Land Is Your Land - Woody Guthrie | This Land Is Your Land - Woody Guthrie | United States | exact |
| Goodnight, Irene - Lead Belly | Goodnight, Irene - Lead Belly | United States | exact |
| Hoochie Coochie Man - Muddy Waters | Hoochie Coochie Man - Muddy Waters | United States | exact |
| Smokestack Lightnin' - Howlin' Wolf | Smokestack Lightnin' - Howlin' Wolf | United States | exact |
| Boogie Chillen' - John Lee Hooker | Boogie Chillen' - John Lee Hooker | United States | exact |
| Call It Stormy Monday - T-Bone Walker | Call It Stormy Monday - T-Bone Walker | United States | exact |
| Choo Choo Ch'Boogie - Louis Jordan | Choo Choo Ch'Boogie - Louis Jordan | United States | exact |
| Rocket 88 - Jackie Brenston and His Delta Cats | Rocket 88 - Jackie Brenston and His Delta Cats | United States | exact |
| Ko-Ko - Charlie Parker | Ko-Ko - Charlie Parker | United States | exact |
| A Night in Tunisia - Dizzy Gillespie | A Night in Tunisia - Dizzy Gillespie | United States | exact |
| So What - Miles Davis | So What - Miles Davis | United States | exact |
| Take Five - The Dave Brubeck Quartet | Take Five - The Dave Brubeck Quartet | United States | exact |
| The Great Pretender - The Platters | The Great Pretender - The Platters | United States | exact |
| Why Do Fools Fall in Love - Frankie Lymon and The Teenagers | Why Do Fools Fall in Love - Frankie Lymon and The Teenagers | United States | exact |
| That's All Right - Elvis Presley | That's All Right - Elvis Presley | United States | exact |
| Hound Dog - Elvis Presley | Hound Dog - Elvis Presley | United States | exact |
| Maybellene - Chuck Berry | Maybellene - Chuck Berry | United States | exact |
| Johnny B. Goode - Chuck Berry | Johnny B. Goode - Chuck Berry | United States | exact |
| Tutti Frutti - Little Richard | Tutti Frutti - Little Richard | United States | exact |
| Blueberry Hill - Fats Domino | Blueberry Hill - Fats Domino | United States | exact |
| Bo Diddley - Bo Diddley | Bo Diddley - Bo Diddley | United States | exact |
| That'll Be the Day - Buddy Holly | That'll Be the Day - Buddy Holly and The Crickets | United States | credit variant |
| What'd I Say - Ray Charles | What'd I Say - Ray Charles | United States | exact |
| Where Did Our Love Go - The Supremes | Where Did Our Love Go - The Supremes | United States | exact |
| My Girl - The Temptations | My Girl - The Temptations | United States | exact |
| Dancing in the Street - Martha and the Vandellas | Dancing in the Street - Martha and the Vandellas | United States | exact |
| (Sittin' On) The Dock of the Bay - Otis Redding | (Sittin' On) The Dock of the Bay - Otis Redding | United States | exact |
| In the Midnight Hour - Wilson Pickett | In the Midnight Hour - Wilson Pickett | United States | exact |
| A Change Is Gonna Come - Sam Cooke | A Change Is Gonna Come - Sam Cooke | United States | exact |
| Respect - Aretha Franklin | Respect - Aretha Franklin | United States | exact |
| What'd I Say - Ray Charles | What'd I Say - Ray Charles | United States | exact |
| Blowin' in the Wind - Bob Dylan | Blowin' in the Wind - Bob Dylan | United States | exact |
| Like a Rolling Stone - Bob Dylan | Like a Rolling Stone - Bob Dylan | United States | exact |
| God Only Knows - The Beach Boys | God Only Knows - The Beach Boys | United States | exact |
| Good Vibrations - The Beach Boys | Good Vibrations - The Beach Boys | United States | exact |
| Purple Haze - The Jimi Hendrix Experience | Purple Haze - The Jimi Hendrix Experience | United States | exact |
| White Rabbit - Jefferson Airplane | White Rabbit - Jefferson Airplane | United States | exact |
| Light My Fire - The Doors | Light My Fire - The Doors | United States | exact |
| Piece of My Heart - Big Brother and the Holding Company | Piece of My Heart - Big Brother and the Holding Company | United States | exact |
| Proud Mary - Creedence Clearwater Revival | Proud Mary - Creedence Clearwater Revival | United States | exact |
| Crazy - Patsy Cline | Crazy - Patsy Cline | United States | exact |
| Ring of Fire - Johnny Cash | Ring of Fire - Johnny Cash | United States | exact |
| Folsom Prison Blues - Johnny Cash | Folsom Prison Blues (Live) - Johnny Cash | United States | exact |
| Coal Miner's Daughter - Loretta Lynn | Coal Miner's Daughter - Loretta Lynn | United States | exact |
| A Love Supreme, Pt. 1: Acknowledgement - John Coltrane | A Love Supreme, Pt. 1: Acknowledgement - John Coltrane | United States | exact |
| My Favorite Things - John Coltrane | My Favorite Things - John Coltrane | United States | exact |
| Papa's Got a Brand New Bag - James Brown | Papa's Got a Brand New Bag - James Brown | United States | exact |
| Cold Sweat - James Brown | Cold Sweat - James Brown | United States | exact |
| Thank You (Falettinme Be Mice Elf Agin) - Sly and the Family Stone | Thank You (Falettinme Be Mice Elf Agin) - Sly and the Family Stone | United States | exact |
| Give Up the Funk (Tear the Roof off the Sucker) - Parliament | Give Up the Funk (Tear the Roof off the Sucker) - Parliament | United States | exact |
| September - Earth, Wind & Fire | September - Earth, Wind & Fire | United States | exact |
| Superstition - Stevie Wonder | Superstition - Stevie Wonder | United States | exact |
| What's Going On - Marvin Gaye | What's Going On - Marvin Gaye | United States | exact |
| Superfly - Curtis Mayfield | Superfly - Curtis Mayfield | United States | exact |
| Let's Stay Together - Al Green | Let's Stay Together - Al Green | United States | exact |
| Ain't No Sunshine - Bill Withers | Ain't No Sunshine - Bill Withers | United States | exact |
| Fire and Rain - James Taylor | Fire and Rain - James Taylor | United States | exact |
| It's Too Late - Carole King | It's Too Late - Carole King | United States | exact |
| Hotel California - Eagles | Hotel California - Eagles | United States | exact |
| Dreams - Fleetwood Mac | Dreams - Fleetwood Mac | United States | exact |
| Free Bird - Lynyrd Skynyrd | Free Bird - Lynyrd Skynyrd | United States | exact |
| Born to Run - Bruce Springsteen | Born to Run - Bruce Springsteen | United States | exact |
| I Feel Love - Donna Summer | I Feel Love - Donna Summer | United States | exact |
| Le Freak - Chic | Le Freak - Chic | United States | exact |
| Blitzkrieg Bop - Ramones | Blitzkrieg Bop - Ramones | United States | exact |
| Gloria - Patti Smith | Gloria - Patti Smith | United States | exact |
| Rapper's Delight - The Sugarhill Gang | Rapper's Delight - The Sugarhill Gang | United States | exact |
| El Cantante - Hector Lavoe | El Cantante - Hector Lavoe | United States | exact |
| On the Road Again - Willie Nelson | On the Road Again - Willie Nelson | United States | exact |
| Jolene - Dolly Parton | Jolene - Dolly Parton | United States | exact |
| Billie Jean - Michael Jackson | Billie Jean - Michael Jackson | United States | exact |
| When Doves Cry - Prince | When Doves Cry - Prince | United States | exact |
| Purple Rain - Prince | Purple Rain - Prince | United States | exact |
| Like a Prayer - Madonna | Like a Prayer - Madonna | United States | exact |
| The Message - Grandmaster Flash and the Furious Five | The Message - Grandmaster Flash and the Furious Five | United States | exact |
| Walk This Way - Run-DMC and Aerosmith | Walk This Way - Run-DMC and Aerosmith | United States | exact |
| Paul Revere - Beastie Boys | Paul Revere - Beastie Boys | United States | exact |
| Fight the Power - Public Enemy | Fight the Power - Public Enemy | United States | exact |
| Straight Outta Compton - N.W.A | Straight Outta Compton - N.W.A | United States | exact |
| Once in a Lifetime - Talking Heads | Once in a Lifetime - Talking Heads | United States | exact |
| Born in the U.S.A. - Bruce Springsteen | Born in the U.S.A. - Bruce Springsteen | United States | exact |
| Holiday in Cambodia - Dead Kennedys | Holiday in Cambodia - Dead Kennedys | United States | exact |
| Master of Puppets - Metallica | Master of Puppets - Metallica | United States | exact |
| Sweet Child o' Mine - Guns N' Roses | Sweet Child o' Mine - Guns N' Roses | United States | exact |
| Jump - Van Halen | Jump - Van Halen | United States | exact |
| Nasty - Janet Jackson | Nasty - Janet Jackson | United States | exact |
| Smells Like Teen Spirit - Nirvana | Smells Like Teen Spirit - Nirvana | United States | exact |
| Alive - Pearl Jam | Alive - Pearl Jam | United States | exact |
| Black Hole Sun - Soundgarden | Black Hole Sun - Soundgarden | United States | exact |
| Loser - Beck | Loser - Beck | United States | exact |
| Under the Bridge - Red Hot Chili Peppers | Under the Bridge - Red Hot Chili Peppers | United States | exact |
| Losing My Religion - R.E.M. | Losing My Religion - R.E.M. | United States | exact |
| Basket Case - Green Day | Basket Case - Green Day | United States | exact |
| C.R.E.A.M. - Wu-Tang Clan | C.R.E.A.M. - Wu-Tang Clan | United States | exact |
| N.Y. State of Mind - Nas | N.Y. State of Mind - Nas | United States | exact |
| Juicy - The Notorious B.I.G. | Juicy - The Notorious B.I.G. | United States | exact |
| Nuthin' but a 'G' Thang - Dr. Dre | Nuthin' but a 'G' Thang - Dr. Dre | United States | exact |
| California Love - 2Pac | California Love - 2Pac | United States | exact |
| Scenario - A Tribe Called Quest | Scenario - A Tribe Called Quest | United States | exact |
| Poison - Bell Biv DeVoe | Poison - Bell Biv DeVoe | United States | exact |
| Waterfalls - TLC | Waterfalls - TLC | United States | exact |
| Brown Sugar - D'Angelo | Brown Sugar - D'Angelo | United States | exact |
| Doo Wop (That Thing) - Lauryn Hill | Doo Wop (That Thing) - Lauryn Hill | United States | exact |
| Friends in Low Places - Garth Brooks | Friends in Low Places - Garth Brooks | United States | exact |
| Killing in the Name - Rage Against the Machine | Killing in the Name - Rage Against the Machine | United States | exact |
| Lose Yourself - Eminem | Lose Yourself - Eminem | United States | exact |
| In Da Club - 50 Cent | In Da Club - 50 Cent | United States | exact |
| Hey Ya! - OutKast | Hey Ya! - OutKast | United States | exact |
| Get Ur Freak On - Missy Elliott | Get Ur Freak On - Missy Elliott | United States | exact |
| Jesus Walks - Kanye West | Jesus Walks - Kanye West | United States | exact |
| Yeah! - Usher | Yeah! - Usher | United States | exact |
| Crazy in Love - Beyonce | Crazy in Love - Beyonce | United States | exact |
| Crazy in Love - Beyonce | Crazy in Love - Beyonce (feat. Jay-Z) | United States | exact |
| Fallin' - Alicia Keys | Fallin' - Alicia Keys | United States | exact |
| Last Nite - The Strokes | Last Nite - The Strokes | United States | exact |
| Seven Nation Army - The White Stripes | Seven Nation Army - The White Stripes | United States | exact |
| Mr. Brightside - The Killers | Mr. Brightside - The Killers | United States | exact |
| Welcome to the Black Parade - My Chemical Romance | Welcome to the Black Parade - My Chemical Romance | United States | exact |
| Since U Been Gone - Kelly Clarkson | Since U Been Gone - Kelly Clarkson | United States | exact |
| Just Dance - Lady Gaga | Just Dance - Lady Gaga | United States | exact |
| Umbrella - Rihanna | Umbrella - Rihanna | United States | exact |
| Our Song - Taylor Swift | Our Song - Taylor Swift | United States | exact |
| Before He Cheats - Carrie Underwood | Before He Cheats - Carrie Underwood | United States | exact |
| Sicko Mode - Travis Scott | SICKO MODE - Travis Scott | United States | exact |
| HUMBLE. - Kendrick Lamar | HUMBLE. - Kendrick Lamar | United States | exact |
| Alright - Kendrick Lamar | Alright - Kendrick Lamar | United States | exact |
| Runaway - Kanye West | Runaway - Kanye West | United States | exact |
| Thinkin Bout You - Frank Ocean | Thinkin Bout You - Frank Ocean | United States | exact |
| Formation - Beyonce | Formation - Beyonce | United States | exact |
| This Is America - Childish Gambino | This Is America - Childish Gambino | United States | exact |
| Uptown Funk - Mark Ronson and Bruno Mars | Uptown Funk - Mark Ronson (feat. Bruno Mars) | United States | credit variant |
| Blank Space - Taylor Swift | Blank Space - Taylor Swift | United States | exact |
| Old Town Road - Lil Nas X | Old Town Road - Lil Nas X | United States | exact |
| Bodak Yellow - Cardi B | Bodak Yellow - Cardi B | United States | exact |
| bad guy - Billie Eilish | bad guy - Billie Eilish | United States | exact |
| Old Town Road - Lil Nas X | Old Town Road - Lil Nas X | United States | exact |
| drivers license - Olivia Rodrigo | drivers license - Olivia Rodrigo | United States | exact |
| bad guy - Billie Eilish | bad guy - Billie Eilish | United States | exact |
| Kill Bill - SZA | Kill Bill - SZA | United States | exact |
| Anti-Hero - Taylor Swift | Anti-Hero - Taylor Swift | United States | exact |
| Something in the Orange - Zach Bryan | Something in the Orange - Zach Bryan | United States | exact |
| Texas Hold 'Em - Beyonce | TEXAS HOLD 'EM - Beyonce | United States | exact |

## Navigational headers excluded

These are section-transition prose that leaked into the import files as if they
were tracks. They are still present in the installment and region master files;
they are only excluded here.

| Entry | Source |
|---|---|
| Toward the rumba golden age (the odemba template) | `ssa_central_music_1_RUMBA_ROOTS_BIRTH_IMPORT.txt` |
| Toward the 2010s (Afrobeats, singeli & amapiano ahead) | `ssa_east_music_4_BONGO_FLAVA_GENGE_HIPHOP_IMPORT.txt` |
| Toward the electric desert blues (Tinariwen ahead) | `ssa_sahel_music_1_DESERT_SAVANNA_ROOTS_IMPORT.txt` |
| Toward the 1990s desert-blues breakout (roads ahead) | `ssa_sahel_music_2_MALIAN_FOUNDATION_DESERT_BLUES_IMPORT.txt` |
| Toward streaming & the global 2010s (roads ahead) | `south_asia_music_6_MODERN_FILMI_INDIPOP_IMPORT.txt` |
| Toward the 20th century (Western contact & upheaval, roads ahead) | `china_music_1_CLASSICAL_FOLK_ROOTS_IMPORT.txt` |
| Toward Chinese rock (Cui Jian ahead) | `china_music_3_SHIDAIQU_MAO_ERA_IMPORT.txt` |
| Toward the mainland's own pop & rock (roads ahead) | `china_music_4_CANTOPOP_MANDOPOP_IMPORT.txt` |
| Toward Meiji & the West (roads ahead) | `japan_music_1_CLASSICAL_TRADITIONAL_ROOTS_IMPORT.txt` |
| Toward Hibari Misora & the postwar boom (roads ahead) | `japan_music_2_MEIJI_RYUKOKA_ENKA_ROOTS_IMPORT.txt` |
| Toward New Music, City Pop & idols (roads ahead) | `japan_music_3_POSTWAR_KAYOKYOKU_GS_FOLK_IMPORT.txt` |
| Toward the 90s J-pop explosion (roads ahead) | `japan_music_4_NEWMUSIC_CITYPOP_IDOLS_IMPORT.txt` |
| Toward the 20th century (occupation & modern pop ahead) | `korea_music_1_CLASSICAL_FOLK_ROOTS_GUGAK_IMPORT.txt` |
| Toward the 1960s folk-rock-pop explosion (roads ahead) | `korea_music_2_OCCUPATION_TROT_EARLY_POP_IMPORT.txt` |
| Toward Seo Taiji & modern K-pop (roads ahead) | `korea_music_3_FOLK_ROCK_TROT_BALLAD_IMPORT.txt` |
| Toward the global era (BTS & BLACKPINK ahead) | `korea_music_4_KPOP_BIRTH_HALLYU_IMPORT.txt` |
| Toward the Egyptian golden age & the divas (roads ahead) | `mena_music_1_ARAB_CLASSICAL_MAQAM_ROOTS_IMPORT.txt` |
| Toward pan-Arab pop (roads ahead) | `mena_music_2_EGYPTIAN_GOLDEN_AGE_DIVAS_IMPORT.txt` |
| Toward the Maghreb & modern MENA (roads ahead) | `mena_music_4_TURKISH_OTTOMAN_AREBESK_ROCK_POP_IMPORT.txt` |
| Toward French-Maghreb rap (roads ahead) | `mena_music_5_MAGHREB_RAI_GNAWA_AMAZIGH_IMPORT.txt` |
| Toward the mainland & the pop era (roads ahead) | `sea_music_1_GAMELAN_ISLAND_CLASSICAL_IMPORT.txt` |
| Toward the 20th-century pop era (roads ahead) | `sea_music_2_MAINLAND_CLASSICAL_FOLK_IMPORT.txt` |
| Toward dangdut & the modern pop present (roads ahead) | `sea_music_3_CROONER_FILM_ERA_IMPORT.txt` |
| Toward the Caribbean & the surveys ahead (roads onward) | `sea_music_4_MODERN_POP_GLOBAL_IMPORT.txt` |
| Toward Jamaica & the wider Caribbean (roads ahead) | `carib_music_1_CUBAN_AFRO_ROOTS_IMPORT.txt` |
| Toward dancehall & the modern Caribbean (roads ahead) | `carib_music_2_JAMAICA_SKA_REGGAE_DUB_IMPORT.txt` |
| Toward dancehall & reggaeton (roads ahead) | `carib_music_3_CALYPSO_SOCA_WIDER_ISLES_IMPORT.txt` |
| Toward the surveys ahead (roads onward) | `carib_music_4_DANCEHALL_REGGAETON_MODERN_IMPORT.txt` |
| Toward the Silk Road & the Caucasus (roads ahead) | `casia_music_1_TURKIC_STEPPE_THROAT_SINGING_IMPORT.txt` |
| Toward the Caucasus & the modern era (roads ahead) | `casia_music_2_SILK_ROAD_MAQAM_MUGHAM_IMPORT.txt` |
| Toward the Soviet century & modern pop (roads ahead) | `casia_music_3_CAUCASUS_POLYPHONY_DUDUK_IMPORT.txt` |
| Toward the surveys ahead (roads onward) | `casia_music_4_SOVIET_MODERN_POP_IMPORT.txt` |
| Toward Polynesia & the island present (roads ahead) | `pacific_music_1_ABORIGINAL_MELANESIA_IMPORT.txt` |
| Toward Micronesia & the island-pop era (roads ahead) | `pacific_music_2_POLYNESIA_IMPORT.txt` |
| Toward modern Pacific & Maori pop (roads ahead) | `pacific_music_3_MICRONESIA_ISLAND_POP_IMPORT.txt` |
| Toward the surveys ahead (roads onward) | `pacific_music_4_MODERN_POP_IMPORT.txt` |
| Toward the branches & the modern era (roads ahead) | `jewish_music_1_LITURGICAL_ROOTS_IMPORT.txt` |
| Toward modern Israel & the global diaspora (roads ahead) | `jewish_music_3_SEPHARDI_MIZRAHI_IMPORT.txt` |
| Toward the world survey's close (roads onward) | `jewish_music_4_MODERN_ISRAEL_DIASPORA_IMPORT.txt` |
