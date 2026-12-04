

def partone(strings):
    count = 0 
    for s in strings: 
        chars = set(list(s.replace('?','')))
        if len(chars) <= 1:
            count += 1
            continue
        candidate = len(chars)
        changed = False
        for candidate in range(len(chars), len(s)+1):            
            indices = list(set([(c,i % candidate) for i,c in enumerate(s) if c != '?']))
            if len(set([pair[1] for pair in indices])) != len(indices):
                continue
            matches = True
            for i in range(len(s)):
                if s[i] == '?':
                    continue
                if (s[i], i%candidate) not in indices:
                    matches = False
                    break
            if matches:
                count += candidate
                changed = True
                break
        if not changed:
            print(s)

    return count 

assert(partone(["vv??y?"])==5)
assert(partone(["rgbrgbrgbr","?rv","o??v???y","??bg?v??","??b?????","???"]) == 16)

with open("today.txt") as f:
    print(partone(f.read().split()))

assert(partone(["rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r"]) == 16)
with open("today.txt") as f:
    print(partone([''.join(f.read().split())]))
