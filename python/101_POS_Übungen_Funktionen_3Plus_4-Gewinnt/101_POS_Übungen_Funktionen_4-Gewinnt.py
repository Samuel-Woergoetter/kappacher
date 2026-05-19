#import und globale variablen

import os #clear
import random #für random player
from colorama import * #farbe
import io #filehandling
import pathlib #Pfad der Datei
init(autoreset=True)

row = 6
col = 7
feld = []
o = 'O'
x = 'X'
b = ' '
h = row - 1 

def farbegewinner(gewinner):
    if gewinner == 1:
        # Markiere die Gewinnsteine grün (horizontal)
        for i in range(row):
            for j in range(col - 3):
                if feld[i][j] == o and feld[i][j + 1] == o and feld[i][j + 2] == o and feld[i][j + 3] == o:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i][j + 1] = Fore.GREEN + feld[i][j + 1] + Fore.RESET
                    feld[i][j + 2] = Fore.GREEN + feld[i][j + 2] + Fore.RESET
                    feld[i][j + 3] = Fore.GREEN + feld[i][j + 3] + Fore.RESET
                    break  # Nur die erste Gewinnreihe markieren
        # Markiere die Gewinnsteine grün (vertikal)
        for j in range(col):
            for i in range(row - 3):
                if feld[i][j] == o and feld[i + 1][j] == o and feld[i + 2][j] == o and feld[i + 3][j] == o:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i + 1][j] = Fore.GREEN + feld[i + 1][j] + Fore.RESET
                    feld[i + 2][j] = Fore.GREEN + feld[i + 2][j] + Fore.RESET
                    feld[i + 3][j] = Fore.GREEN + feld[i + 3][j] + Fore.RESET
                    break
        # Markiere die Gewinnsteine grün (diagonal von unten links nach oben rechts)
        for i in range(row - 3):
            for j in range(col - 3):
                if feld[i][j] == o and feld[i + 1][j + 1] == o and feld[i + 2][j + 2] == o and feld[i + 3][j + 3] == o:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i + 1][j + 1] = Fore.GREEN + feld[i + 1][j + 1] + Fore.RESET
                    feld[i + 2][j + 2] = Fore.GREEN + feld[i + 2][j + 2] + Fore.RESET
                    feld[i + 3][j + 3] = Fore.GREEN + feld[i + 3][j + 3] + Fore.RESET
                    break
        # Markiere die Gewinnsteine grün (diagonal von oben links nach unten rechts)
        for i in range(3, row):
            for j in range(col - 3):
                if feld[i][j] == o and feld[i - 1][j + 1] == o and feld[i - 2][j + 2] == o and feld[i - 3][j + 3] == o:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i - 1][j + 1] = Fore.GREEN + feld[i - 1][j + 1] + Fore.RESET
                    feld[i - 2][j + 2] = Fore.GREEN + feld[i - 2][j + 2] + Fore.RESET
                    feld[i - 3][j + 3] = Fore.GREEN + feld[i - 3][j + 3] + Fore.RESET
                    break
        return 0
    elif gewinner == 2:
        print(Fore.GREEN + "Spieler 2 hat gewonnen!")
        # Markiere die Gewinnsteine grün (horizontal)
        for i in range(row):
            for j in range(col - 3):
                if feld[i][j] == x and feld[i][j + 1] == x and feld[i][j + 2] == x and feld[i][j + 3] == x:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i][j + 1] = Fore.GREEN + feld[i][j + 1] + Fore.RESET
                    feld[i][j + 2] = Fore.GREEN + feld[i][j + 2] + Fore.RESET
                    feld[i][j + 3] = Fore.GREEN + feld[i][j + 3] + Fore.RESET
                    break  # Nur die erste Gewinnreihe markieren
        # Markiere die Gewinnsteine grün (vertikal)
        for j in range(col):
            for i in range(row - 3):
                if feld[i][j] == x and feld[i + 1][j] == x and feld[i + 2][j] == x and feld[i + 3][j] == x:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i + 1][j] = Fore.GREEN + feld[i + 1][j] + Fore.RESET
                    feld[i + 2][j] = Fore.GREEN + feld[i + 2][j] + Fore.RESET
                    feld[i + 3][j] = Fore.GREEN + feld[i + 3][j] + Fore.RESET
                    break
        # Markiere die Gewinnsteine grün (diagonal von unten links nach oben rechts)
        for i in range(row - 3):
            for j in range(col - 3):
                if feld[i][j] == x and feld[i + 1][j + 1] == x and feld[i + 2][j + 2] == x and feld[i + 3][j + 3] == x:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i + 1][j + 1] = Fore.GREEN + feld[i + 1][j + 1] + Fore.RESET
                    feld[i + 2][j + 2] = Fore.GREEN + feld[i + 2][j + 2] + Fore.RESET
                    feld[i + 3][j + 3] = Fore.GREEN + feld[i + 3][j + 3] + Fore.RESET
                    break
        # Markiere die Gewinnsteine grün (diagonal von oben links nach unten rechts)
        for i in range(3, row):
            for j in range(col - 3):
                if feld[i][j] == x and feld[i - 1][j + 1] == x and feld[i - 2][j + 2] == x and feld[i - 3][j + 3] == x:
                    feld[i][j] = Fore.GREEN + feld[i][j] + Fore.RESET
                    feld[i - 1][j + 1] = Fore.GREEN + feld[i - 1][j + 1] + Fore.RESET
                    feld[i - 2][j + 2] = Fore.GREEN + feld[i - 2][j + 2] + Fore.RESET
                    feld[i - 3][j + 3] = Fore.GREEN + feld[i - 3][j + 3] + Fore.RESET
                    break
        return 0
    else:
       gewinner = 0

def initboard(row, col, b):#Initialisierung von Spielfeld
    for i in range(row):
        feld.append([])
        for a in range(col):
            feld[i].append(b)
    os.system("clear")
    return feld

def ausgabe(gamecounter):#Ausgabe Von Spielfeld2

    os.system("clear")
    print(Fore.BLUE + "~~~~~~~~~~~~~~~~~~~~~~~~~~~~~")
    print(Fore.BLUE + f"\tViergewinnt Nr. {gamecounter}")
    print(Fore.BLUE + "~~~~~~~~~~~~~~~~~~~~~~~~~~~~~")
    print(Fore.MAGENTA + "\t Spielfeld")
    print(Fore.MAGENTA + "-----------------------------")

    for i in range(len(feld)):
        print(Fore.MAGENTA + "| ",end="")
        for j in range(len(feld[i])):
            print(feld[i][j], end='')
            print(Fore.MAGENTA + " | ", end='')
        print(Fore.MAGENTA + "\n-----------------------------")

def eingabe(col, row, h, player):
    o = 'O'
    x = 'X'
    print(Fore.YELLOW + f"Spieler {player}",end=', ')#eingabe
    #case = 1
    user_input = eingabe_isint(case = 1)
    
    while True:
        if 0 <= user_input < col:#überprüfung ob spalte voll ist
            if feld[0][user_input] != b:
                case = 2
                user_input = eingabe_isint(case)
            else:
                for row in range(len(feld)-1, -1, -1):
                    if feld[row][user_input] == b: #schauen wo spielstein gesetzt werden kann
                        h = row
                        break
                break
        else:# wenn spalte ungültig ist
            case = 3
            user_input = eingabe_isint(case)

    if player == 1:
        feld[h][user_input] = o# setzen von Spielstein und Spielerwechsel
        player = 2
    else:
        feld[h][user_input] = x
        player = 1
    return player

def eingabe_isint(case):
    is_int = False
    
    if case == 1:
        user_input = str(input("Bitte gib die Spalte ein:"))
    elif case == 2:
        user_input = str(input(Fore.RED + "Diese Spalte ist voll. Bitte gib eine andere Spalte ein."))
    elif case == 3:
        user_input = str(input(Fore.RED + "Ungültige Eingabe. Bitte gib eine gültige Spalte ein."))

    while is_int == False:
        if user_input.isdigit():
            user_input = int(user_input)
            break
        user_input = str(input(Fore.RED + "Bitte gib als die Spalte eine Ganzzahl ein!"))
    user_input -= 1
    return user_input

def gewinnueberpruefung(row, col, feld, counter):
    gewinner = 0
    row = len(feld)
    col = len(feld[0])
    print(counter)
    if counter >= 42:#gleichstand
        gewinner = 3
        return gewinner
    
    for i in range(row):
        for j in range(col - 3):#vertikal
            if feld[i][j] == o and feld[i][j + 1] == o and feld[i][j + 2] == o and feld[i][j + 3] == o:
                gewinner = 1
                break
            if feld[i][j] == x and feld[i][j + 1] == x and feld[i][j + 2] == x and feld[i][j + 3] == x:
                gewinner = 2
                break

    for j in range(col):
        for i in range(row - 3):#horizontal
            if feld[i][j] == o and feld[i + 1][j] == o and feld[i + 2][j] == o and feld[i + 3][j] == o:
                gewinner = 1
                break
            if feld[i][j] == x and feld[i + 1][j] == x and feld[i + 2][j] == x and feld[i + 3][j] == x:
                gewinner = 2
                break

    for i in range(row - 3):
        for j in range(col - 3):#diagonal
            if feld[i][j] == o and feld[i + 1][j + 1] == o and feld[i + 2][j + 2] == o and feld[i + 3][j + 3] == o:
                gewinner = 1
                break
            if feld[i][j] == x and feld[i + 1][j + 1] == x and feld[i + 2][j + 2] == x and feld[i + 3][j + 3] == x:
                gewinner = 2
                break

    for i in range(3, row):#diagonal
        for j in range(col - 3):
            if feld[i][j] == o and feld[i - 1][j + 1] == o and feld[i - 2][j + 2] == o and feld[i - 3][j + 3] == o:
                gewinner = 1
                break
            if feld[i][j] == x and feld[i - 1][j + 1] == x and feld[i - 2][j + 2] == x and feld[i - 3][j + 3] == x:
                gewinner = 2
                break
    return gewinner

def gewinn(gewinner,gamecounter):
    if gewinner == 1:#ausgabe ob spieler gewonnen hat
        file(gamecounter)
        farbegewinner(gewinner)
        ausgabe(gamecounter)
        print(Fore.GREEN + "Spieler 1 hat gewonnen!")
    elif gewinner == 2:
        file(gamecounter)
        farbegewinner(gewinner)
        ausgabe(gamecounter)
        print(Fore.GREEN + "Spieler 2 hat gewonnen!")
    elif gewinner == 3:
        file(gamecounter)
        ausgabe(gamecounter)
        print(Fore.GREEN + "Unentschieden!")
    else:
        gewinner = 0

def file(gamecounter):
    meineDatei = "gamedata/spielergebnis.txt"#öffnen von Datei zum Speichern von Spielfeld
    datei = open(meineDatei, "a")


    datei.write("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~\n")
    datei.write("Viergewinnt")
    datei.write(f"\tSpiel Nr:{gamecounter}")
    datei.write("\n~~~~~~~~~~~~~~~~~~~~~~~~~~~~~\n")
    datei.write("\t    Spielfeld\n")
    datei.write("-----------------------------\n")

    for i in range(len(feld)):
        datei.write("| ")
        for j in range(len(feld[i])):
            datei.write(feld[i][j])
            datei.write(" | ")
        datei.write("\n-----------------------------\n")
    datei.write("\n")
    datei.close()#schließen von dateien

def Zaehler():
    anzspiel = open("gamedata/anzspiel.txt", "r")#öffnen von counter zum auslesen von spieldurchläufe
    gamecounter = anzspiel.read()
    anzspiel.close()

    gamecounter = int(gamecounter)#umwandlung und erhöhung von counter von str zu int und zurück
    gamecounter += 1
    gamecounter = str(gamecounter)

    anzspiel = open("gamedata/anzspiel.txt", "w")
    anzspiel.write(gamecounter)#öffnen zum schreiben von spieldurchläufe
    anzspiel.close()
    return gamecounter

def main():
    #auslesen vom Pfad der Datei somit mus man nicht manuell den Pfad eingeben und kann von überall gestartet werden
    os.chdir(pathlib.Path(__file__).parent.absolute())
    counter = 0
    player = random.randint(1,2)# auswahl von spieler
    initboard(row, col, b)
    gamecounter = Zaehler()
    while True:
        counter += 1# counter für gleichstand
        ausgabe(gamecounter)
        player = eingabe(col, row, h, player)
        gewinner = gewinnueberpruefung(row, col, feld, counter)
        gewinn(gewinner,gamecounter)
        if gewinner != 0:#zum beenden wenn jemand gewonnen hat
            break

main()
