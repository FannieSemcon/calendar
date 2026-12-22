/*
 * Date logic for the web calendar: Swedish time, ISO 8601 weeks, Monday first.
 * Works both as a plain <script> in the browser (window.SwedishCalendar) and as a Node module (tests).
 *
 * Calendar dates are represented as Date objects at UTC midnight, so they are always read and
 * formatted in UTC. Only swedishDate() looks at the Swedish time zone.
 */
(function (root, factory) {
  'use strict';
  if (typeof module === 'object' && module.exports) {
    module.exports = factory();
  } else {
    root.SwedishCalendar = factory();
  }
})(typeof self !== 'undefined' ? self : this, function () {
  'use strict';

  var TIME_ZONE = 'Europe/Stockholm';
  var MS_PER_DAY = 86400000;

  var partsFormat = new Intl.DateTimeFormat('en-CA', {
    timeZone: TIME_ZONE, year: 'numeric', month: '2-digit', day: '2-digit'
  });
  var longDateFormat = new Intl.DateTimeFormat('sv-SE', {
    timeZone: 'UTC', weekday: 'long', day: 'numeric', month: 'long'
  });
  var dayNameFormat = new Intl.DateTimeFormat('sv-SE', { timeZone: 'UTC', weekday: 'long' });

  /** The calendar date in Sweden at the given instant, as a Date at UTC midnight. */
  function swedishDate(instant) {
    var parts = {};
    partsFormat.formatToParts(instant).forEach(function (p) { parts[p.type] = Number(p.value); });
    return new Date(Date.UTC(parts.year, parts.month - 1, parts.day));
  }

  /** Monday = 0 ... Sunday = 6. */
  function dayIndex(date) {
    return (date.getUTCDay() + 6) % 7;
  }

  /** ISO 8601 week number: the week that contains the year's first Thursday is week 1. */
  function isoWeekNumber(date) {
    var thursday = new Date(date.getTime() + (3 - dayIndex(date)) * MS_PER_DAY);
    var yearStart = Date.UTC(thursday.getUTCFullYear(), 0, 1);
    return Math.floor((thursday.getTime() - yearStart) / MS_PER_DAY / 7) + 1;
  }

  /** Full date in lower case, e.g. "måndag 7 december". */
  function longDate(date) {
    return longDateFormat.format(date);
  }

  /** Capitalized three-letter day name, e.g. "Mån". */
  function shortDayName(date) {
    var name = dayNameFormat.format(date);
    return name.charAt(0).toUpperCase() + name.slice(1, 3);
  }

  /** Sentence about the week, e.g. "och vi är i vecka 50!". */
  function weekSentence(weekNumber) {
    return 'och vi är i vecka ' + weekNumber + '!';
  }

  /** Everything the page shows for the week that contains the given instant (default: now). */
  function currentWeek(instant) {
    var today = swedishDate(instant || new Date());
    var number = isoWeekNumber(today);
    var monday = today.getTime() - dayIndex(today) * MS_PER_DAY;

    var days = [];
    for (var i = 0; i < 7; i++) {
      var date = new Date(monday + i * MS_PER_DAY);
      days.push({
        date: date,
        shortName: shortDayName(date),
        dayNumber: date.getUTCDate(),
        isToday: date.getTime() === today.getTime()
      });
    }

    return {
      today: today,
      number: number,
      todayText: longDate(today),
      weekText: weekSentence(number),
      days: days
    };
  }

  return {
    swedishDate: swedishDate,
    dayIndex: dayIndex,
    isoWeekNumber: isoWeekNumber,
    longDate: longDate,
    shortDayName: shortDayName,
    weekSentence: weekSentence,
    currentWeek: currentWeek
  };
});
