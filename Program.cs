/*
 * Copyright (C) 2026 ZMS
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */
int myNumber = 367600;
string myString = myNumber.ToString();
string myString2 = "Podana liczba to :";

Dictionary<char, int> myCounter = new Dictionary<char, int>();

foreach (char myDigit in myString)
{
    if (myCounter.ContainsKey(myDigit))
    {
        myCounter[myDigit]++;
    }
    else
    {
        myCounter[myDigit] = 1;
    }
}

Console.WriteLine(myString2 + myString);
foreach (var myPair in myCounter)
{
    Console.WriteLine($"myDigit {myPair.Key} wystepuje {myPair.Value} razy.");
}