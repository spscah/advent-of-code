def partone(fn, offset=0):
    with open(fn) as f:
        input = f.read().splitlines()

    seed = input[0].split(" ")[1]
    start = int(input[1].split(" ")[2]) + offset
    length = int(input[2].split(" ")[2])
            
    pattern = seed
    counter = 1
    overalllength = len(seed)
    fudge = ''

    while overalllength < (start + length):
        token = pattern[:counter][::-1]
        pattern += token
        fudge = pattern[0]
        pattern = pattern[1:]
        counter += 1
        overalllength += len(token)

    return pattern[start-counter:start-counter+length]

def parttwo(fn, offset=0):
    with open(fn) as f:
        input = f.read().splitlines()

    seed = input[0].split(" ")[1]
    start = int(input[1].split(" ")[2]) + offset
    length = int(input[2].split(" ")[2])

    rv = ""
    for i in range(length):
        position = start + i
        while position >= len(seed):
            step = int((1+ 8*(position-len(seed))-1)**0.5) // 2
            ingroup = position - len(seed) - step*(step-1) // 2
            position = 2 * step - 2 - ingroup
        rv += seed[position-1]
    return rv            



assert(parttwo("test.txt") == "dceacbed")
print(parttwo("today.txt"))

assert(parttwo("test.txt", 100_000_000_000_000) == "edebcaac")
print(parttwo("today.txt"), 100000000000000)
