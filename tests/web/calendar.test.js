// Tests for the web calendar's date logic (web/calendar.js).
// Run from the repository root with: node --test tests/web/calendar.test.js
'use strict';

const { test, describe } = require('node:test');
const assert = require('node:assert/strict');
const calendar = require('../../web/calendar.js');

/** A calendar date as the module represents it: a Date at UTC midnight. */
function date(year, month, day) {
  return new Date(Date.UTC(year, month - 1, day));
}

describe('isoWeekNumber', () => {
  const cases = [
    ['an ordinary day', date(2026, 12, 22), 52],
    ['the first Monday of ISO year 2026', date(2025, 12, 29), 1],
    ['New Year\'s Eve that already belongs to next year\'s week 1', date(2024, 12, 31), 1],
    ['New Year\'s Day that still belongs to last year\'s week 53', date(2027, 1, 1), 53],
    ['a Sunday at the end of week 53', date(2021, 1, 3), 53],
    ['the Monday after week 53', date(2021, 1, 4), 1],
    ['a leap day', date(2024, 2, 29), 9],
    ['midsummer week', date(2026, 7, 1), 27],
  ];

  for (const [name, input, expected] of cases) {
    test(`${name}: ${input.toISOString().slice(0, 10)} is week ${expected}`, () => {
      assert.equal(calendar.isoWeekNumber(input), expected);
    });
  }
});

describe('dayIndex', () => {
  test('Monday is 0 and Sunday is 6', () => {
    assert.equal(calendar.dayIndex(date(2026, 12, 21)), 0);
    assert.equal(calendar.dayIndex(date(2026, 12, 22)), 1);
    assert.equal(calendar.dayIndex(date(2026, 12, 27)), 6);
  });
});

describe('swedishDate', () => {
  test('winter: the day changes at 23:00 UTC', () => {
    assert.deepEqual(calendar.swedishDate(new Date('2026-12-22T22:59:59Z')), date(2026, 12, 22));
    assert.deepEqual(calendar.swedishDate(new Date('2026-12-22T23:00:00Z')), date(2026, 12, 23));
  });

  test('summer: the day changes at 22:00 UTC', () => {
    assert.deepEqual(calendar.swedishDate(new Date('2026-06-30T21:59:59Z')), date(2026, 6, 30));
    assert.deepEqual(calendar.swedishDate(new Date('2026-06-30T22:00:00Z')), date(2026, 7, 1));
  });

  test('New Year arrives in Sweden before it does in UTC', () => {
    assert.deepEqual(calendar.swedishDate(new Date('2026-12-31T23:30:00Z')), date(2027, 1, 1));
  });
});

describe('Swedish texts', () => {
  test('longDate is lower case with weekday, day and month', () => {
    assert.equal(calendar.longDate(date(2026, 12, 22)), 'tisdag 22 december');
    assert.equal(calendar.longDate(date(2026, 12, 7)), 'måndag 7 december');
  });

  test('shortDayName is three letters with a capital, Monday to Sunday', () => {
    const names = [21, 22, 23, 24, 25, 26, 27].map((day) => calendar.shortDayName(date(2026, 12, day)));
    assert.deepEqual(names, ['Mån', 'Tis', 'Ons', 'Tor', 'Fre', 'Lör', 'Sön']);
  });

  test('weekSentence mentions the week number', () => {
    assert.equal(calendar.weekSentence(50), 'och vi är i vecka 50!');
  });
});

describe('currentWeek', () => {
  test('describes an ordinary week', () => {
    const week = calendar.currentWeek(new Date('2026-12-22T12:00:00Z'));

    assert.deepEqual(week.today, date(2026, 12, 22));
    assert.equal(week.number, 52);
    assert.equal(week.todayText, 'tisdag 22 december');
    assert.equal(week.weekText, 'och vi är i vecka 52!');
    assert.deepEqual(week.days.map((d) => d.dayNumber), [21, 22, 23, 24, 25, 26, 27]);
    assert.deepEqual(week.days.map((d) => d.shortName), ['Mån', 'Tis', 'Ons', 'Tor', 'Fre', 'Lör', 'Sön']);
  });

  test('marks exactly one day as today', () => {
    const week = calendar.currentWeek(new Date('2026-12-22T12:00:00Z'));

    assert.deepEqual(week.days.map((d) => d.isToday), [false, true, false, false, false, false, false]);
  });

  test('a week can span two months', () => {
    const week = calendar.currentWeek(new Date('2026-07-01T12:00:00Z'));

    assert.equal(week.number, 27);
    assert.deepEqual(week.days.map((d) => d.dayNumber), [29, 30, 1, 2, 3, 4, 5]);
    assert.equal(week.days[2].isToday, true);
  });

  test('a week can span two years', () => {
    const week = calendar.currentWeek(new Date('2027-01-01T12:00:00Z'));

    assert.equal(week.number, 53);
    assert.equal(week.todayText, 'fredag 1 januari');
    assert.deepEqual(week.days.map((d) => d.dayNumber), [28, 29, 30, 31, 1, 2, 3]);
    assert.deepEqual(week.days[0].date, date(2026, 12, 28));
  });

  test('uses the Swedish date late in the evening, not the UTC date', () => {
    // 23:30 UTC on Sunday is already Monday in Sweden, so a new week has started.
    const week = calendar.currentWeek(new Date('2026-12-27T23:30:00Z'));

    assert.deepEqual(week.today, date(2026, 12, 28));
    assert.equal(week.number, 53);
    assert.equal(week.days[0].isToday, true);
  });

  test('defaults to the current time', () => {
    const week = calendar.currentWeek();

    assert.equal(week.days.length, 7);
    assert.equal(week.days.filter((d) => d.isToday).length, 1);
  });
});
