# calendar-creator
Creates an HTML file of a pre-1962 Catholic calendar for a given year. Displays fast and abstinence days symbollically on the calendar also.
The file produced is named like so: calendar_{year}.html

## Liturgical rules

The calendar follows the **pre-1955 (Divino Afflatu) rubrics** and the 1954 General Roman Calendar.

- **Ranks.** Each feast has its real rite: Double of the I class, Double of the II class, Greater Double, Double, Semidouble, Simple, or Commemoration (`Calendar/Sanctoral.cs`). Sundays, ferias, vigils and octave days have their own ranks.
- **Precedence.** When several celebrations fall on one day, the highest-ranking one is the Mass. The rest are printed after it as commemorations. The full order is documented in `Calendar/PrecedenceLevel.cs`. In outline:
  - Greater Sundays of the I class (Advent I, Lent, Passiontide, Easter, Low Sunday, Pentecost) and privileged days (Ash Wednesday, Holy Week, Easter and Pentecost weeks) exclude every feast.
  - Greater Sundays of the II class (Advent II–IV, Septuagesima–Quinquagesima) admit only I-class feasts.
  - Other Sundays admit I- and II-class feasts and feasts of the Lord.
  - Palm Sunday, the Ascension and the Vigil of Pentecost admit no commemoration of a feast. All Souls admits none at all.
- **Transfers.** A Double of the I or II class that is impeded moves to the next day not occupied by another such feast. For example, the Annunciation in Holy Week moves to the Monday after Low Sunday. Lower feasts are only commemorated. Within the octave of Corpus Christi (or the Epiphany) an impeded feast is commemorated instead (e.g. the Queenship of Mary on May 31).
- **Octaves** are the Mass when nothing outranks them, and are otherwise commemorated after the saint of the day, Sundays included. Exceptions:
  - A Double of the I or II class omits a day within a common octave (St. Joseph, St. John the Baptist, Sts. Peter & Paul, the Assumption, All Saints, the Immaculate Conception). The privileged octaves of Christmas, the Ascension and the Sacred Heart, and every octave day, are still commemorated.
  - The octave is not repeated where the day already names it ("Sunday within the Octave of Christmas", the Commemoration of St. Paul on June 30).
- **U.S. feasts** from the proper calendar of the United States are marked "(U.S. only)".
- **Fast and abstinence** follow the 1917 Code as given by [Catholic Candle](https://catholiccandle.org/2019/12/22/1476/) (`Calendar/FastingRules.cs`):
  - **Lent:** fasting every day. Abstinence on Ash Wednesday, Fridays and Saturdays.
  - **Fridays:** abstinence all year.
  - **Ember days and the vigils of Christmas, Pentecost, All Saints and the Immaculate Conception:** fasting and abstinence. A vigil falling on Sunday is kept on Saturday. The vigil of the Assumption has no fast (in the U.S. it is kept on the vigil of the Immaculate Conception instead).
  - **Exceptions:** never on Sundays or holy days of obligation.
