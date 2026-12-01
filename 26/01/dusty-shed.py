from collections import Counter 


def partone(fn):
    with open(fn) as h:
        values = map(int, h.read().split())        
        
        rv = 1
        for pair in Counter(values).most_common(3):
            rv *= pair[0]
    return rv

assert(partone("test.txt") == 186276)
print(partone("data.txt"))


def parttwo(fn):
    with open(fn) as h:
        values = map(int, h.read().split())        
        
        rv = 1
        for pair in Counter(values).most_common()[-3:]:
            rv *= pair[0]
    return rv

assert(parttwo("today.txt") == 193050)
print(parttwo("data.txt"))
