import sys

if __name__ == "__main__":
    r = {
        1000: "M",
        900: "CM",
        500: "D",
        400: "CD",
        100: "C",
        90: "XC",
        50: "L",
        40: "XL",
        10: "X",
        9: "IX",
        5: "V",
        4: "IV",
        1: "I"
    }
    f = open(sys.argv[1])
    for l in f:
        o = ""
        for k in r:
            q, l = divmod(int(l), k)
            o += r[k] * q
        print(o)