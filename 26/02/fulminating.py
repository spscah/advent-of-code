
def partone(program):
    outline = "roygbv" * len(program)
    current = 0
    for c in program:
        current += outline[current+1:].index(c) + 1
    return current

with open("today.txt") as f:
    today = f.read().strip()

assert(partone("obbvb") == 16)
assert(partone("roygbv") == 11)
assert(partone("vbgyor") == 30)
assert(partone("vvvvvv") == 35)

print(partone(today))

def parttwo(program):
    pattern = "roygbv"
    distance = 6*program.count("r")
    current = "r"
    for c in pattern[:0:-1]:
        if program.count(c) > 0:
            distance += (pattern.index(c) - pattern.index(current) + 6 ) % 6
            distance += 6*(program.count(c)-1)
            current = c
    return distance

assert(parttwo("rybryb") == 32)
assert(parttwo("groovyyoyo") == 55)
assert(parttwo("roygbvroygbvroygbv") == 103)

print(parttwo(today))