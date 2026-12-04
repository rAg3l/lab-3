using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Project
{
    static class AuthorPresentation
    {
        private const int PortraitWidth = 96;
        private const int PortraitHeight = 116;

        // Фото заранее уменьшено и сохранено как RGB-данные внутри программы.
        private const string PortraitPixelsBase64 =
            "IBANIRIPIRIPIhMPIRINKBQSLxgULxYTXT0wtZVxtZp4t554uqB7vKJ+vKJ/vKOBvaaDvqeDvqeBwquGxa6Jxq+Kxa6Jxq+Kx7CL" +
            "yrOMy7SNzLWQzbaR0LmU1L2Y1b6Z18Cb18CZ1b6Z1r+a1b6Y1L2Y1r+c3caj2MGe0bqV0LmR0bmQ0biP0biP0biP0biP0rmP0biN" +
            "0LaL0LWL0LWLz7WHzrSGzLKEzLKEy7GDyrCEyq6EyK6Ax62Ax6t/xat9xKp8w6l8w6l8xKd+xKd9xKd9wqV7wKV7w6Z8w6V4w6V4" +
            "w6V4wqR5waN6waN5waN3wKJ4wKJ4wKJ6wKF6v6B5vqB5vZ94vZ53vJ93vKB4uZ93uJ92uJ52up93vqV9wquDHw8MHxANIBAPIRIP" +
            "IBANJRIPLhcTMBcTTzElsJBruJ16uqB9vaOAvqSCv6WDv6aDv6iEv6iEwaqFxa6JyLGMyLGMyLGMyLGMy7SPzLWQz7iT0LmU0LmU" +
            "07yX18Cb28Sf28Sf2sOe2cKd2sOd2sOb18Cb2cOe3sik2MGe1L2Z07yX07uT1byT1byT1byT1byT1r2T1LuQ07mO1LiO07eN0raM" +
            "0LWLz7WJzrSGzbOFzLKGy7GFyrCCyK6Bx61/xqx+xat9xat9xap+xKl+xKh+w6d9xKd8xad8xKZ6xKZ5xKZ5w6V4w6V5wqV6wqR6" +
            "waN5waN5wKN5waN5waN7wKJ6wKF6v6F4vqB5vaF5vKB4vKB4up93vKB4vaF5wqmBxKuDKRYSJhQQJhMPJRIPIRAMJRENLRYSLxYR" +
            "RSgcrYlmvKB7vKJ/wKWEwaaFwqiFwqmFwaqFwquGxK2Ix7CLyrOPy7SPzLWQzLWQzbaRz7iT0ruW07yX1b6Z2MCb2sag38ij3cah" +
            "3cah3seg38ig3sef3cae3Mae4Mql2cOg2MGe2MGd2L+X2L+W2L+W2sGY28KZ2cCW2L+U2L+U17+U1ryR1bmP1LiN0riK0beJ0LaI" +
            "z7WHzbOFy7GDya+ByK6Ax61/xqx+xqx+xat9xap/xKh/xKl8xap8xql8xah7xad6xad6xKZ5xKZ5xKZ6w6V7w6V7w6V7wqV7wqR6" +
            "waR7waN6wKJ5wKJ5v6F5vqF5vKB4vKB4vKB4vaF5vqR7xKuDxayFOSAYNh8YNR4YNh0XNBwXMxsWMhsUMRkSOx4TpHtfwaKAwaaE" +
            "xKqHxKuJxKyJxK6Jxa6Jxa+KyLGMyrOOy7SRzreT0LmU0bqT0bqV0ruW1L2Y1b6Z2cOe28Wf3Mii4Mqm4cql4Mmk4Mmk4cqk4suj" +
            "4Mmj4syk5c+q3cah3cai3seg3cWd3cWc3MOa3MSa3cSb3MSb28KY3MOZ2sKY2L+V172R1ryO1buN1buN07mM07WJ0bSIz7OFy7GD" +
            "yrCCyK6Ax61/xqx+xqx+xqx+xat/x6uAxat/xKt8xKp8xqh7xqh7xad6xad6xad8xKZ6xKZ8xKZ8xad8xKZ8wqR7waN5wqR6waN5" +
            "waN5wKJ4v6J4vaF4vaF4vqJ5wKZ9xayExayFQSYbQCQZPyIYQCIZQCIaPyIZOiEXNhsRXDcosYNlxKWDx62JyrGOyrORybKQx7GM" +
            "ybKOyrOPzLWRzraTzreU0LqX0ryZ1b+b1r+b1r+b2MGc2sSf3Mii3cmj38uj482p5c6q482p48yo482n5M6p4syn5dGq6dWv5M6o" +
            "48+p5dGr6NKq5tKr5dGo4s+n4s+n48+n5c+p5c6m48yj4cif3saX3MOU2cCT176P1buN1biM1LaK0rWG0LOFzrGEzLCCy6+Bya+A" +
            "yK6AyK6AyK6AyKyAxat9x6t9x6t9xap+xql8xqh7xqh7xqh7xad9xad9xad9xqh9xad9xKZ8w6V7wqR6wqR6wqR6wqR6waN5wKN4" +
            "v6J4v6N6xKqCxq2FxqyERiceRSUcQiQaQiQaQiQaQSIZOx8UUC4hqHVWtodkyKqHzLOQzraUzreUzbaTzLWSzbeUzbeUz7iV0LmW" +
            "0bqX072Z1L6b18Og3cej3cek3cei3Mii3sqk4Mym5M6p59Gt59Gu5tCt5dGs6NWx6tax7Nqz7du059Sy3cmp07ybxaiPvZyFtY56" +
            "qIFuqIFupoBwn31wn4BzoYZ3p5B/tJ2Kwa6TyreX1cKd3Mag3cad3cWb2L6S1rqL07eI0bOG0bOG0bSFzbOEy7GDy7GCya+ByK6A" +
            "x61/x61/x61/xqx+xat9xap8xKp8xKl7xql8xql8x6l/xqh/xah9xad9xKZ8xKZ8xKZ6w6V7w6V7w6V7waN5wKN5wKV7xayEx66G" +
            "xaqBSCkeSCkdRycdRCYcQyQbPyEXQiIXoG9UyJh1yqyMxKaDzbWS0LqX07yZ0ruX0buW0buX0buY0buY0ruY0ryZ1b+c2cOg3Maj" +
            "4Mqm482q4Myo4s6o4c6o49Cr6dWx6dWx6dax79y28d+948+yyrCXs5SDtJCCroN7lGVfhFJPe0RCdDo4czw5bTk2ZjQ0aDc3ZzY3" +
            "Zjc3YjU3XjM0XTQ2Xzo6ZEJBeV5Zj3Jqpoh8uJ6MzLSZ1L6b2sSZ2b+S17uN07mM0beIzrSGzbOFy7GDy7GDyrCCya+Byq6Bx61/" +
            "yKx+xqx9xat9xat9xat9xat9x6qAxql/xap+xKl7xad8xad9xKZ8xad8xKZ6w6V5wqR6wqV7wad9x62FyK6FxaqBSiscTCwdSise" +
            "RycdRSUcQSIViVxEypFv07uf4c6uwaJ9z7iV07yZ1b+c1sCc1MCb1b+b1sCd1b+c07+c1b+c2MGe28Wi38un48+r5tCt48+r5tOu" +
            "5tOu69iz8d+79uXD6t27ybOamXxtfFJPeUhLfEtSi2Jjf15aUjo5PSovNiQoMiIlLyAjLR8iLyAjLBwfRS8wNiAjMBseNR8jNyIl" +
            "OSElPiQlSi4wWDQ3aDs/e0VJkllbonButYyBw6aM0buY2cOZ2MCU1LqM0LaIz7SIzrSGzrSGzLKEzLCEyq6AyK6Aya1/x61/xqx+" +
            "xqx+xat/xap+xat9xqx+xqx+xql7xah7xah7xqh7xad6w6Z4w6Z5waZ8w6l/yq6Gya2FxKl/TC0eTSsdTCkdSiobQyQVdEk01p9+" +
            "mXBXwbCZ5tSxwqN+0bqX1L2a1sCd2cOg28Wi2cOg2cOg2MKf2MKf18Of2MSh28ek4M2p59Wx59Wy6daz69i28d+79uXC4s+0qY+A" +
            "b05IVzAyVi8wUTAxSzA2TztBaFtcWlJQNzExMCotLiksLygrLSUoLiQnMCYnQTIteWJRUDs0KyEjKCEkKSIlJiEjIx4gIRscIhsc" +
            "KR4fLx8gOyUlTy4vbDs9iElKomdgtId1xKeJ1r+X2sKX1buQ0riJ0beHzrSFy7GDy6+Cy6+By66Bya2Ax61/x61/xqx+xqx+xqx+" +
            "x61/x61/xat8xKl+w6l8xKl7xad6xad6xKd6wqh7yKyDy6+GyKyDxKl/US4gTisdTisdSikaXjYm1p1+uYtudltLtaWP6966w6R/" +
            "07yY1b+c2cOg3sil38ml3Mik2saj2cai2cai2sej28ik3sun49Ct6di07dy58+K/+OfE3ceroIBzbkRGVCgtRSImNR8jLyIkMCgp" +
            "OjI1RkBCZF5fU05NNjAxMSstLCcqJCElIx4iIx0iSjs2p4hnnHxYooNfZVJJIBkeKSIlKCMlJiEjJCEiJCIjJCMjIiEhISAfHh0d" +
            "IR0fKx8iQSQqYzM3jVFOrndpwpyG1LyX28OS1buKz7aFzbOEzbGDy7GDzLCCy6+ByK6AyK6AyK6AyK6ByK6Bx65/x61/xat9xat9" +
            "xat9xKp8xKl8w6l7w6l7xKl+ya2Ey6+Gya2Dx6uAUy4hUS0hTiseUSsdwItwzp59dFtKcllIpZV+8OXDxKWB1L2Z1sKc3cej3sql" +
            "38ml3cmm3cml3Mml3Mml3cql38yo49Cs6Nay7d259+rE59OyqYh0cURCVy8zRCYqMx4hKB0eJiEhJyQlLSgoNzIxSERCYl1bUUtL" +
            "NzExMCosQjg0Y1JFX0w9UD41RzUtlndWpYVen4BcTjoxKyAhHxYbIRsfIBwfJCEjJiEjJiMkJCIhJCEgIyAgJCEiJCEjIh4gIBwf" +
            "LyInVTE0gkhKrG5qyaCM2MCY2cCQ0beJzrSGzbOEzbGDy7GDyrCCyrCCyrCCya+Bya+ByK6AyK6Ax61/x61/xqx+xqx+xat9xKp8" +
            "xat9xqyAy6+Gy6+GyKyCx6uAVTAiVC8hUCodn25a9r2dgGVNZlRCdV5Ino139OrLyKmD1r+a2cWf38un38yo38un3sum3sum3cqm" +
            "38yn4c+q5dKu59ax8eS99OTAwp+OgFBKWjAxPyQpLB0iJyAiIyAhIx8gJCAhJiIjKyYmMS0qSERAYl5bTklJNy4wLCYpd2VVemFL" +
            "nn5bspJqd15Ddl1GdFpCim5SaE84oYRhiG1QhWtZT0I8JB8iJiEjJiIjJCIjJCEiJCEgIyAgJCEgJCAhJSAhJiEjJiMlLiQmRyos" +
            "fUJHr3Fty6eO2sKY1buN0beIzrSEzbODzLKEzbGDzLKEy7GDy7GDyrCCya+Bya+ByK6ByK6Ax62AxqyAxat/x6uAya2DzLKKzLCH" +
            "yKuByKuAVTEhUSsegFJF8ryhrIhsdGNMaFZAemhPnI929+3QyquF18Cc28ej4M2p4s+r4c6p4c6o4M2o4M2p4s+r5tSv7Nq29+rD" +
            "6dKwnXBpVy81OSAlJxseJBwfJB4hIx8hISAhIh4gIyAhJiIjKyYmMS0pSUU/YF1XSkVDNi8wJyAjRTYyOiwnjnNQoYJVsZFmXEc5" +
            "IRUVb1dApYVdu5pspIRgaE9CinJhKiQlJiIkJiEiJCIiJiMjJCIhIyAgIyAfIyAfIR8fIyAgKCMkKyUnKyUnKyEkSiouiU1RvIZ7" +
            "1buU2sOT07mJ0bSFzrSFzbOEzrSGzbOFzLKEy7GDy7GDyrCCy6+Eyq6EyK6DyKyCx6uByKyCy6+GzbSLzLCHyayCyauBVTAhaj80" +
            "5LGbyaGGb1xIempTZlU9fWpSlYdv9u/SzK6H2MCd3cqm49Cr5dKs5tOt5NGs5NGs5NGt5tWw7t64+OvG0bSYd0xEOSAjJhseIhse" +
            "IBkdIBsdHxscHRscHxsdIR0fIR8gJCEjKiUlMi0nSkU+X1tXRkJBMywtTDsyg2pRTToxaVJAiWxHn4BVi3BTSjcsjHFQlnZPrIxj" +
            "clpGLyIdQjQwIx0gJyIkJiEjJCEiJCEgJCEgJCEiJCEgIyAfIyAfIyAgJCAgJiIjJyIkJyQlKyYoMSMmZjc7sHNs0bOT3cWW1bmJ" +
            "0LaGz7WHz7WHzrSGzrSGz7OHzbOFy7GFy7GGy7GHyrCFyq6Eya2DyK6Dy7KIzrSMzLCHyq2Dyq2DWTIlzKGP6MCkb1pIblxMf21Z" +
            "Z1U/fWtTj4Fp9O/Sz7OM2MCd3syn4tCq49Cs5tOu59Sw5tOu59ex7+G7+OvEuZWBVzAoKhoZIxwdHxocHhkbHRgaHRkaGxkaGxka" +
            "HRscHhweHx0fIx8iKSQmMCspSkQ+YVtTZlpMjXRatJNuspFqjG9OTjkseV5BpodcspJnsJBnuZlukHFObFI9Uz8yj3VSmn9dRDkw" +
            "HRkdIyAiJCEiIR8gIyAgIyAhIyAfIyAfJCEgIyAfIyAgIB4fHx0eHhwdJyIkLikrLygrSS0yk1hXyaiO3sia1r6O0rmK0beI0LWJ" +
            "z7WHz7aHz7WHzLOIzbOIzLOIzbGHy7GGy6+FyrCGz7aMzrWLzLCHyq6Eyq6DupeI/+PKf2hTX048bl1Kfm1aZlU/fWxTjX5n8u7U" +
            "07qT2cGd4M6p4s+q49Cq5dOt5tWx6diz7+G7+OvEs4t6SiQiKhoZIxwcHhkaHBcZGxcZGxcYHRgaHBgaGxkaHRobHxseIBwfIR0h" +
            "JyIkQDUweGRTpIpquJdxxqJ9wp99rYxonn9aWUAsknRRooJbhGRGe1o+oYBbr49nZ087gmlKvJhl0q13zKh0eGROIRwgHRoeIR8g" +
            "IR8gIyAhIyAgIyAfIyAfIyAfIR8fIR8fIB4fHhwdHx0eJCAhLyosNi8yQCouiE9RyqSO38ud17+P07mM0beJ0LeI0LaI0LaKzrWK" +
            "0LaLzbSJzbSJzLOIy7KHzbSJ0biNz7aLzrKIzLCFzLCC///rkIJxWEk5Xk87bFtIf3BZaVhCfmxUinpj7unP176b28Kb49Cs5dKu" +
            "5dOu5tav6dm08eG8+ezHrIR1SiQlKhwcJBsbHRcZGxYYGxYYHBcZGxYYHBcZHBgZGxkaGxkaHRkbIBwfPjY0aldHooVkw6N8wqJ6" +
            "rYxmqIZgtZRwsI1qp4dhkXJPmHlVdVY6bEw4cFE8d1Y9oYJbblQ4jW9LwZ5syKNw2LN95sGKqYpkQTUwFxQZHR0eIR8gIR8gIyAg" +
            "IyAgIyAfIyAfIyAhIR8gIB4fIB4fIB4fIB4fLSkqPDY3Qi8yg09Px5+K4cud2MCQ1LyN0rmN0riN0rmO0rmO0rmOz7aLz7aLz7aL" +
            "zrSJ0LeM0rmO0rmO0LeLzbOHzrKEnZSDIBMPX1JBV0k2ZlhFfm5aa1pFfW1ViHhe6OTM3MSh2sCZ5NKt59Ww59ax6Niz7uC7/fLL" +
            "tpN/QRoeKBkZJBwbHhcZGhYXGxcYGxYYGxYYHBcZHRgaHBgZGhgZGxkaGhgaIR0fWk9If2hSooVhu5pzvp51vJtzupZwwp97s5Bt" +
            "nHxbmXpYj3FPbk41bEw3dlZAaUkxlHVRoIFao4Rcvp1wuJRmvphmv5lmyaBsx6R2cV1OIBkdGhgbIR8gIR8gJCEgIyAfIyAgIyAh" +
            "IyAhIR8gIR8gIR8gHx0eIyAhLSkqPzk5Sjk5ekhIxp+L5c+h2cGU176T1b2T1b2T1r6V1LuS0rmO07mP0rmO0rmO1byR1r2S1r2S" +
            "07qOz7WHz7OFDwEAFwsHWk4+TkMwXlA/empXbl1IfWxViHhe4d3H4Mqq2b+Y5tSv6dez6diz7N23+u7GzbOYTykpJRUWIRkXHRgY" +
            "GhYXGBYXGxcYGxYYGhYYHBcZHBcZHBgaGhgZGxkaHRscHhweJB8iLSgpRT00dWROh3RbhW5UkHZgkXNeoIBjmntcoIBimHpZjnBR" +
            "dlc+eFg+gmJFnH1Ynn5YoIBaooJcsY1ixaBxwZlnxJ5ryaRxzah6pIZoTkI5HRsdIBwdIx4fIx8fIyAhIyAhIx8hIyAhIx8hIB4f" +
            "IB4fIB4fIB4fKicoQz08Tz4/g1JQz6yS5dGk28WZ2MKY18GX18GX1r+V1r+V1r6U1b2S176U2cGX28KX176S07mM0LWHz7OFEgoE" +
            "EgoESj8xTkEvV0k6b2FOc2NNe2pTi3ph3NfE49Cv2b2W6Ney6tq169u19Oa+59GvYzs3JxYWIBcWGhUVFxQWFxUWGBYXGBUWGBYX" +
            "GRcYGxYYGhYYGhgZGxkZGxkaHRsdIR8gJiMlLSgpOTMwT0lATUhAMi0tJSAiRDMwf2RNTDguWEQ5g2dOqIhkn4FhnoFjqIlpnX5d" +
            "k3ZWhmxQc1lCn4Jkro9pooBZpoJcpoRgl3xck3lciXRhMy0tHxsdIx4gIx8gIyAhIyAhIyAiIx8hIx8hIR8gIR8hIR8hIR8gIR8g" +
            "KSUmRDw9VEBCiFdV17ma5tKm3Mac3MWc28Sb2sOa2cOZ2cOZ2sOa28Oa3MSb2sGX1byQ0riK0LaIz7WHFw0HDwgDSj81Xk5AUkY2" +
            "XE88dmdReGlRi3ll1M6759a02ryU6tiy7t638eG79unBimZYMBcVIRkWGhUUFxMUFxQVFxYWFxUWFxUWGBYXGBYXGhYYGhYYGRcY" +
            "GhgZHRobHhwdIB4fJiMkLScoPTU0VE5ISUVBMS0vIR0kaVdHtJZtX0g5KBgXhGlPoIFcqIpos5V3tZZ3fmNILhwYQi8odF1JNisn" +
            "LCUmLSYnMCgqKiQnKCMlJR8iIBwfIx8iIyAhIyAhJCEiIyAhIyAhIx8hIyAhJCAiJCEiIyAiIyAhIR8gIyAhJCEiKiYnQTo8Vj9A" +
            "l2hm48yp4s+k4Mqi38mh38mg38mg3ced3ced3sed3cad2sGX1r2S07mN0beJ0beIFw0JEAkFNywmbF9QQTMmSz8veGlUdGVOinli" +
            "ysOu7N+93L6V7du18OC6+e7FvKKLOxsdJRkXHBYVFhMTFhMUFxQVFxQVFxUWFxUWGBYXGBYXGBYXGRcXGhgZGxkaGxkaHRobHx0e" +
            "JiIjLScpPTQ0UUpJRT9ALyouJCElQjs1mYBcr5Fsg2hSnH9flndTlndRnH1ZnH1YlHdWYUs8ln1hmoBkIRseIyAkIR8iIx8iJCEk" +
            "JCIkJCEjJiIkJCEjJCAiJCEiJCAhJCEiJCEiIyAhIyAhJCEiJCAiIyAhIyAhIyAhJCEiIyAhJCEiKycoQz0+Wzw/rX517dyy59Sq" +
            "5dGo5tKp5NCn4c2j4c2j482j38mf2sOY17+T1buQ07mO07mMFQ4JDQgGOjAqfHBcd2tXaVxKcWJOdGVOinpgw7qh8OTC272V7ty2" +
            "8uW87t23Z0RBJxYaHxcYGBUWFhMUFxQVFxQVFxQVFxUWFxUWFxUWGBYXGBYXGBYXGhgZGhgZGxkaHRobHhwdJCAiLCYoOzQ0TkdG" +
            "Qjs8LCcqJiMmHRsfNi8sVEY/PC0si3FZoYJdmHlUnn9bpYVgf2hSZlNFqY5zjXVgIh0eIR8iIx8iIx8hJiEjJiEjJiEjJCEiJSAi" +
            "JCAhJCEiJCEiJCEiIyAhIyAhIR8gIyAhIyAhIyAhJCEiJCEiJCEiJCEiIyAhJCEiMy4vRz08bEA90KyN8eW46tiv7Nmw6Nas59Sq" +
            "59Sq5dKn4Myi2sab2cGW176T1byR07qPFA0LFw8ObF9OnpJ0ysGk2tO2hndec2FLiHhfuK+W8ujH2ryU7tu1/OzErI56NRgdIhcb" +
            "GxYYFhUWFhMUFxQVFxUWFxQVFxQVFxQVFxUWFxUWGBYXGRcYGRcXGhgYGhgZHRobIBwdIh0fKyYnPjc3TEVEPDY2KiUoJCEkIyAh" +
            "HhwfHRoeGxkdNywsjXJWoYFdpYVjfGRPKyUlIBscT0M8KyUkHx0gIx8iIR8hIR8hIiEhJCAiJCIjJCIjJCIjJCIjIyAhIyAhJCEi" +
            "JCEiIyAhIR8gIyAhIyAhIyAhJCEiJCEiJCEiJCEiJCIiJCMiJiQlOjUzRTcxjFlM7Naz8uW87d226tqz6tqz69qw5tSp4s6k3Mie" +
            "28SZ2cGW17+T1LyQEwwLSD01oZV5uK6Q5+LF+/nbnIxxb11GiHlfsKaQ9ezM2ryT8d646dWzXDo4JxgbHBcYFxYXFxQVFhMUFxQV" +
            "FxQVFxUWFxQVFxUWFxUWFxUWFxUWGBcXGhgYGhgYGhgZHRkbIBweIh0fKyUoQDg7S0NGOTQ1JiQmIx8iIR8hIx8hIh4hIR0gHBgd" +
            "U0E5r45vkndgMysqHRweHx0eHRscIB4gIh4gIh4gIx8hIyAhIyAhIR8gIyAhJCEiJCIjJCIiJCEhIyAfJCEhJCIiJiMjJCEiIyAh" +
            "IyAgJCEiIyAhJCIjJCIiJCEiJCEhJiQjJyUlLikpQz03VDk0uo5++vHL8ea/7uO77uK7696259Wu49Cn38uh3Mid28SZ2sGW1r6R" +
            "NSojj4Bss6mK3di7/fzkzsiqgW9VdGJKh3dep5uF9u3O3L6V+ea8rZR/KxYZHxcYGhYWFxUWFxQVFhMUFxQVFxMVFxQVFxQVFxUW" +
            "FxUVFxUWGBYXGhYYGhgZGhgZGhgZHRscIBweJB8hKyYoQDg8SkBENS8xJCIkIx8iIh4hIh4hIR8hIx4gIh4gKCIgm4FrVkU8Hxob" +
            "Ix4gIh4gJCAhJCAiIR8gIh4gIyAgIR8gIyAhIyAhIR8gIR8gJCEiJCIjJCEiJCEgJCEgJCEgJCIiJiMjJCEhJCEhJCEhJCEiJCEh" +
            "JiMjJiMiJCIhJyUkKSYlKSYlODEuSDs2cklG5dK3+fLM8ujD7+W/7OC46dmy5tSr49Cm38uh3Mic28SY2cGViHdktKiJ0suv9vXc" +
            "9vXedWdMfGtRdWNLhnddnpB48uzL3b+V9uC3ak5FIBQVGxcXGBUWFxUWFxUWFxQVFxUWFxQWFxUWFxUWFxUWFxQWFxUXFxUXGhYZ" +
            "GhYZGRcYGhgZGxkaIBwdJSAiLSgqQTk9Rz5CMiwvJCAjIh4hIR8hIx8hIx8hJB8hJB8hIx4gOjItKiMhJB8fIx0fJB4hJSAiJCEj" +
            "IyAhJCEiJCEiJCEiJCEiIR8gIR8gIR8gIR8gJCEiJCIiJCEgJCEgJCEgJCIhJCIhJCIhJCIhJCIiJiMjJCIhJiMjJiMjJyUkKSYl" +
            "KicmKiYmLSgnQjcyTjYztJGA//rV9ezI8ejD7+W/7OC46Nix5dOs4s+l3sqf3Maa2sOXwLKSx72g8vDY///u082xW0gxgHBWdmVO" +
            "hndemIty8OnK48ab2LyYPSMeHBYWFhUVFxQVFxQVFxUWFxQVFxUWFxQWFxQWFxUWFxUWFxQWGBUXFxUXFxQXGhYYGRcYGRcYGhga" +
            "IBweJCEkLikrQDk8QTs/LyotJCAiIh4gIh4hIx8hJSAiJSAiIx8gIx4gIBsdIh0fIx4gJB8hJB8hJCEiJCIjJCEiJCEiJiIjJCEi" +
            "JCEiJCEiJCAiIR8gIyAhIR8gJCAgJCEhJCEhJCIhJCIhJCIhJiMjJCIhJiMiJiMjJiQkJiQkJyUkKSUlKSYlKSYlKycmKycnMiwr" +
            "Qzg2dlJN8eHI/fjX9+7K8+nE7uS97N+36Nix5dOq4c2k3cme3caatqyO6ujQ///t6efQp5t+ZlhCemtUeGlShndelIVt7OXJ7dGm" +
            "poZvKBQWGhUWFhMUFhMUFxQVFxQWFxQWFxQWFxQWFRQUFxQVFxUWFxUWFxUWFxUXGBYXGhYYGxcZGRcYGhgZHRscJiEjLikrPzk9" +
            "Pzo+LCgqIh4gIB4fIx8hIx8hIx8iJCAiIx4hIx4gJB8hJB8hJB8hJB8hJCAiJCIjJCEjJCEiJCEiJCEiJCIjJCIjJyIkJCEiIyAh" +
            "Ix8gIR8fIx8fJCAfJCEgJiIhJiMiJiIiJiIiJiMjJiQkJiMjKSQmJyUlKSUkKSYlKiYmKycmLCcnLCgnLSgpPTY2VD09yrCe///i" +
            "+PLR8+zI8unE7uS+6t2159av49Gn4Myh38ib5eHG+vvm///wqaCHlIZscGNMcmZPeGlSgnRcj4Fo5+HG7tSsclNHHxIVGhYXFxQV" +
            "FxQVFxQVFxQWFxUWFxUWFxUWFxUWFxUWFxUWFxUWGBYXGBYXGRcYGBYXGRcYGhgZGhgZHRscIx8hLiksPzk9PTc6KyYoIh4gIh4g" +
            "Ix8hJCAiIx8hJB8hJB8hIx4gJB8iJB8hJB8hJB8hJCAhJCAhJCAhIyAhIyAhJCEiJCAhJCEiJiEjJiEjJCAiJCAiJCAgIx8eIx8e" +
            "JCAgJyIiJiMjJiIiJyIiKSQlJyQlJyQlKiUlKyYmKyYmKiYlLCcnLSgoLyoqLikoLSgoNjEwTT4+nHtu/fvh/Pja+fPT8+zI7+bA" +
            "7eG56dmy5dOp4c6i3sqa9vbg///y2Na/c2hOlIpve25WbWFKeWtTgXNbjn5l4tu/586pTjIsHRQWFxUWFxUWFxQVFxQVFxQVFxUW" +
            "FxUWFxQVFxQVFxQVFxUWFxUWFxUWGBYXGRcYGRcYGRcYGhgZGxkaHhweJB8iLyksQDg7OzQ3KiUnIh4gIR8gHx4gHx0gHx0gIBwf" +
            "HxseHxoeIBseIRwfIBwfIB4gHx4fIB4gIB8gIB8gISAhISAhISAhJCAiJSAiJSAiJSAiJiEjJyIjJCEhJSAgJCEgJyIiKCMkKCMj" +
            "JyQkKiUlKiUlKiUlKyYlLCcnLCcnLCcnLCcnLSgoMCspMCspMCwqNS8sTEA7dVpS8unT//7n+vbY9e7N9OvG7+W+696059Wr4s+j" +
            "4Mqc/v/s+/vooJh+Z19GjoRqg3deaFxEfXBXf3FYjn1j3tW517+hNx4bGxYYFxUWFxQVFxQVFxQVFxQWFxQWFxQWFxQVFxQVFxUW" +
            "FxQVFxUWFxUWGBYXGBYXGRcYGRgYGhkZHRobHRscJCEjLyotPTY4NzEzKSQmJB0gIhsfJxwgLhshNB0jOR8jOx8kPB8kPh4lPR4l" +
            "PSAmOh8kNBwhMhwhMR0iMB0jLh4jLB4jKiAiJB0fIyAhJCAiJB8hJiEjJyIkJyIiJiEhJyIiKCMjKCMjKSQkKiUlKyYmLCcmLCcn" +
            "LCcnLSgnLCcnLSgoLSgoLiooMS0qMS0qMi0sNjAsS0A5YUxF2c28///s+/nb+PPT8+zJ8efB7OC36Net5NGl4syf///zzcu0in9n" +
            "Zl1Fg3lfjIFmY1c+gHNagHBWjnxi1s2xv6yYJxIVGhYYGBYXFxUWFxUWFxUWFxUWGBUYFxUWFxUXFxUWFxUWFxUWFxUWFxUWFxUW" +
            "FxUWGRcYGhgZGhgZGxkaHxsdJCIkMiwvQDU4QS80QCYsSCMtTyUwViQuYCctYictYSUsXyQqXiMpWB8mWiAqWh8pXB4mYyQqZCYs" +
            "YyUtYSUtXyYuXSUtVyUsTCAmOhshKhwfIx0fIx8hJiEiKCIiKCMkKCMkKSQmKiUmLCYmKyYmLCcnLikpLykpLikpLSgoLSgoLiko" +
            "LiknMCwpMi4qMi4sNC8uODEuRz03XEpCwLSl///u/Pvf+/bY9/DP8+nE7eK56tmv5dOo4s6h8PDdm5J9joNrY1tCeW5VlYdtYFQ7" +
            "gXVbfWxTj31jzsSpq5WFIw8PHBcYGBYYGBYXFxUWFxUWGBUXFxUXGBYXFxUWGBYXFxUWFxUWGBYXGBYXGBYXGRcYGRcYGRcYGhgZ" +
            "HRobIBweJyEkQCovXTc/YTE6YyUxZiQvZyQvaCEqZyAnYx4kcjMvczYyZCsom25duJF9s4t3hlJJaiQpayEmbh8ncR8qdiQtdiQt" +
            "dSQtcyMrZyAlWSMnSCEmMR4iJx8iJyIkKiUnKiUnLCUnLSYnLygoLScnLikpLykpMCkoLyopLykoMSspMSwqMCwpMS0qMi4rNS8t" +
            "NzEvODEuQjg2W01GsKKX///x/fzj/Pja+fLS9evH8OW86t2x59Sp48+imZF+jIFqkYdtaV9FdGlQmo5zX1I6gXNaemtRkH9kxbqf" +
            "nod3JRISHRgZGhgZGRcYGBYXGBYXGBYXFxUWFxUWFxUWGBYXFxUWFxUWGBYXGBYWGBYXGRcYGRcYGRcYGhgZHRocKBwfRiQrYy82" +
            "cTU9biw1cCUwcCQvciUtciMrciMmoWZI0KNxvJBnu5d2vp6BkWtYqodw1riVn3Fho3Jav4pngS4veh0rfSMsfSQtfSQtfSYseict" +
            "dCgtYycsTiMmNR8jLSMlLScoLicnLicnLygoMCoqMSoqMCkoMSspMispMispMywqMi0qMy0qNS4sNS8tNzAuOTIwOTIxQzk3Xk5J" +
            "p5eQ///w/v/n/vrd/PXU9+7J8OW9696x59Wp48+ifXNYiX9kkYdsbWJIbWFJm490YlY8gHNYempQkH9lvLCSinJfIxMTHhkZGhgZ" +
            "GRcYGBYYGBYXGRcYGBYXFxUWGBYXFxUWGBYXGBYXGBYXGBYXGRcYGRcYGRcYGhgYGxcZKRwfSyMqZCoxcS82dzM6eCwzeicvfCQu" +
            "eyQteCAnrm9P5bp647l8w59xy62Hg1xMl1xPjGFXtpyCxaeE17uN9dWU2ad4iy4yhCIsgyMshCQthCYtgyYtgicsfCcscygrYyYs" +
            "SSMmNiMkMCgnMCkpMSopMSopMisqMywqMispMywqMywqNC0rNC0rNS4sNS8tNzEuNzAuNzAvPDU0RTs6Xk5Ln4yI///s/v7l+/fZ" +
            "9/DP8unC7OC16Nes4tCj4MqcgHdchHpfkIZqcWdMZlhCmo1yZVdAf3BWempPj35juKiKgmlXIRMSHxoaGhgZGRcYGBYXGRcYGRcY" +
            "GBYXGBYXGBYXGBYXGBYXGhYXGhYXGRcYGBYXGRcXGRcYGhgZKRodSyMpYCQsbCcvejM4gDU7gC40gSkufiQsizk2n1dC2atx47d1" +
            "1qpvy6d3q5Bug1JIiDsxhVVKnoVuyqyJw6Z97cuN+NiWu3pcgRYlhiIriSUuiyYyiicwhycuhCgtgCcrfCguciguWygrOiQjMCgo" +
            "MSooMispMywqMywqMywqNC0rNC0qNC4rNS4sNi8sNi8tODEuNzAuOTIuPTY0Rz48YVRSm4iE//7q/v3i+vbX9u3J8OW9696y59Wp" +
            "4c2g38eYgXdcf3VajoRoeG1SYVY+l4pua19HfG9WemxSj35isKKCinNjIBISHxoaGxkaGBYYGBYXGRcYGRcYGRcYGBYXGBYXGhYX" +
            "GhYYGhYXGxcXGxcYGxcXGxcYGxcZKRkdSiAkXiMqaSQsdCgvgzU8hzY8hC40gioxfCErt3ta4rx95rp957p90aZyyqV2pYhmckU8" +
            "hT41bEE2sJZ8w6aHv6F87MqL8tCP3bF7nk8/iSUuiiUxiyQxjCYwiycwiScuhygthCgtgCkseisvYSotOyYmMignMysqNC0rMywq" +
            "MywrNC0qNS4rNi8tNS8tNi8tNzAuODEuNi8sOTMtQDkzSD86ZFZVnIuF///o/Pre+PLR8+rF7uK36tmu5dKl4cue3seXiH5hfXNY" +
            "jYNmfXNYX1Q9kYVpdGhPdmpRe2xTj35iq518k35uIhQUIBsbGxkaGhgZGRcYGRcYGhgZGhgZGRcYGRcYGRcYGxcYGxcXGxcWGxYX" +
            "HBcYHBcZJRkbSiElXCImZSEqcCUteiszhzY8iTY8hC40gioweyErqWtK2rJz3bJ33bF4xJtrtJFlyKqCZ0o4XTgqhmdSz7OTr5V8" +
            "x6qG68uO58eH6cmK57+Ilzk5iyMujSYvjCYvjScwjigxjCcviSkugicsgSkseiwvXyksOiYlMyknMysqNi0rNi0rNy4qNzAsNzAs" +
            "Ni8tNzAsOTIuOTIuNi8rOTIsQDoyTEQ7ZVZRnIuD/v3k+/fY9u/L8Oe/696y59Wp4s6g38mY3cWUo5l2enBVi4FkgnhdXlI9i39l" +
            "fHFYcGRMfW1Ujn1hqJt6m4RzIhQVIBsZGxkZGxkZGRcYGRcZGRcYGRcYGhgZGRcYHBgZHBgZHBcYGxYWHRgYHRgYHxcaQB4jWyIn" +
            "YCEnayQqeCowfy41hzY7iDY6hC0zgysxgisysXlV4rp/1Kpw1apyxJxrpYNcvZ13vqB/spd5w6SGr5J4rpF42rqJ5MGF6MaK6MSG" +
            "3Kt4jywvjSYvjicwjygxjygxjygxkCkwjykwiScthScrhCssey0vVykqNyYlNSsqNi0rNi8rNy8rNzAsNi8rODEuOTIuODEuOTIu" +
            "NzAsODIrPjgwT0Q8aFZOmYl9/v3f9/HM8uvD7eO46dyw5NKl4cub3saV28OQva+KenBUiX9jiH1hX1Q8gnZchHhgal1HfXBVjHtf" +
            "pZR1pZF/IBQUIBwcHhoaGxkYGhgZGhgZGhgZGhgZGhgZGhgZGhgZGhgZGxkZHBgXHBgYHRgYMhseVSInXh8kZyIndCctfiwygzE2" +
            "iTg7hzU5gywygigxizo60qZ53bN64rh/0ahxzahzuJVrmnlaoYFisZJyooNnnH9pwaN+376H5sKG47+C6cWHxZBmiiIqjiYujicw" +
            "jicwjygwkCkwkioxlSwykSwwjikviysuhi0tdysuSSQmNSopNy4rNy8rODAsODAsOTEsOjItOjMtOTIuOTIuOTIuOzUtPzgxUUVA" +
            "alhRoI+A/vzb8+zF7+W66t6y6Nes49Cj38mZ3cWT2sKPx7aNem9ThXtfjIFlYFY+em5UjYBoZlpEfnBWinldoY9wtqOMKhseIRwc" +
            "IBsbHhoaHRobGxkaGxkZGxkaGhgaGxkaGxkYGxkYHRkYHRgYHRkZIhcYRh8jXCAnYyEmcCUreikveykwgzI1ijk9hzU5gysxgSYu" +
            "diAmlmFJv5tqvJhot5Rmr49kq4tllndYjW5QkHJUkHNXmXxlrZBvr49ou5twvp1yvZxvv5dwjz85ji0yjSMujiYvjyYvkykwlCow" +
            "ly0zly0xli0xkCwwiiorhiwtbSksOSUnNCwqNy8pOTEqOTErOTEsOzMtOjMuOjMuOjMuOTIuOzQuQzw5VktJa1lUq5mI//nT8ee9" +
            "69+z6Ner5NGk4cue3seX28OR2MCNz76SfXJWgXdbjYJmZFlBc2hNk4dsY1VAf3FYiHdbnItsyLaYPSonIx0cIh0cHxsaHRsaHRob" +
            "HRobHRoaGhgZGxkaGxkZGxkYHRkZHhkZHRkZLxodVCInXh8mayMpdSYteikwfCwwgjA0iTg8hDY4hDk3h0g/hlZHimZMkHJQhGlL" +
            "gWdLg2hKhWpKg2lMg2lNgmdNgGZNh21VhGtTgmhTgWZQhmtTknVamXdbnXxemnJZmWNSmltOlkhAkjYzlCoulSgwlysyly0zliwy" +
            "kSwwiyorgywuTygoNSsnNy8oOTEqOjIrOjIrOjMtOjMuOzMuOjMuOjMuPDUySUJBXFFPa1xWr6GJ/PPH7OC06dis5NGk4sye3siX" +
            "28OR2L+M1buI08GUiH1ffXNYjoNmaF1Da2FGl41vYVU/f3FZg3RZloVm0cCcWEM3IxwbIh0dIRwcHRsbHRsbHRsbHRscGxkbHRoa" +
            "HRoZGxkYHRkYHRgYHxkZPx4gWyAmZyEnciUrdycseigsfSksgDU0iE1Ejl9RjGlVh2dSgmNOdlZBcVU/dVxEblY+cVg9dFw/b1Y7" +
            "aVE6alA6cFY+dFpDdFtFd15JemBKc1hDYUAzakU5clA+fl9IjG9VmHldoH9io3phoWtYnVJImDs5mC4wmSovly0vkS4sjTAtaiwp" +
            "OCYhOC4nODApOTErOjIsOjItOzMuPTQvPTQvOzQvQTo1T0ZEY1lUaltTxbWV9+u96dit5dOm4c2f3siX3MSS2MCN1byI07eC1MKW" +
            "k4VleWxSj4Rmb2RKZVtCmY5wY1hBf3FZg3JYlIFm0sCbg2xVIhkXJCEhIh4dHhwcHRscHRscHRscHhobHhoaHhoaHRkZHhcZGxkY" +
            "IhcYTCAiYh8kbiIodiQqeCYpfTQwhk5DiWNRimtWgmROcFI7ZkUwY0AwXzorakoziG5WhGtThmxTjHJYiG9WiG1Ui3BWjXBUkHNY" +
            "kXRck3hfk3hflHldfV9JclI+bUs4bEw4b1E7bE02cFA3fV1DjG1QnH1eo4FjonFYoFRHoEtBlTkzjjcydzUvPSUfNywkOjApOjIr" +
            "OjIsOjItOzMuPTQvPTQvPDUuRD03VExGaWBZb11V4c6l8eCx5tOl4s6f38iY3MSR2cGN1byI07eEz7R/1MOVoJBudmtQjIJidWpR" +
            "YFU+mIxwZltCfHBWgHBWk4JmyLeUr5d8KBwZKSMjIx4eIBwcHx0dHhwdHRsbHRsaHRsaHxoaHhkZHBgYFhUUJhQUVB8iZiAlcCcp" +
            "ejkzgU9BhWFOfGFLd15Hd15HcFU+eFxEfmJKgmdOhWpOiW9ThWpSg2dQhWpShmpShGlRiGpSiGtShWZOhWZPiGlSi2xWjG5YiGpU" +
            "j3FYlXhbl3xflHpclnxelXpclXtakXZVj3FRiWxKhGhGiG1Nk3VVon5hpXtgl2hQjl9JVDcsMSQfOS4nOTEqOjIrOzMuPTQvPTQu" +
            "PTUuPzkwR0E4WlFIb2Rdhm9i8t+u6tem5c+e38iV3MSQ2cGN176K1bmE0bSAzbF+1MKUrJt4dWtPiX9he3BVXlI+l4tvbGBIeGxT" +
            "gHFWlIJkvKuL2L6bOiojKyYkJiEhJB8fJB8fIR0dIBwbHhwcHRsaHxoaHhkZFxUULCUdWEAxZTgsdEM3fldFel5HdVtEdVtDd15H" +
            "fmZOhm5WgWdQgGFMe1tIck89cUw7cUk9b0Q+bkFAaj08aDo5ajw4aTs3ZTc0ZDczYTUyZDc1YjQyZjQ0ZzQ1ajU0dD87eUc/ekc/" +
            "fUxDgVJHjmVRkm1SmHdanX9fnYJglntYkXNTimtNhWZHel5AgGFEp4hkalM+NisjOi4nOTEqPTQtPTUvPTUuPzcwRD00TEY6YFVK" +
            "cGFdpIx09uCs5tCd38iV3MSQ2cCM176K17qF07WAzrF7y6950L6QuKZ/dWtPiH1hgnZcXFA7koZqdGhPcmZNgHBVkX9hsqCB69Gp" +
            "ZEs8LSgmLCclKCMjJiEhIx4eIh0dHx0dHhwbIBsbGBYWLCUceWFJemFFeV9GdltDcVhAcVhCd15IfGNKfWRLfGBLellHbkM5Zzgz" +
            "Yi4tXScmWyYoWSYrWCYtUCApTR4kTCEmQx4gPBseNhgcNBgZNRcZNxcbORgcOxgdPxodRh0iTiAhVyIkYSMpaiQucCgzcCwzcSot" +
            "cy8peTwvhVU/k3FTlXZXlntbkndYiW5Qdls+p4pisJFlXUo3NSoiOzAoOzMsPTQtPzUuRTs0SkM3VEs8ZltQcF9byK6L8Nmh48uW" +
            "3sWP3MKM2L6I17qE1LeBz7J8y654ya14z7yOwrCGeG1RhHpdh3xhW1A9in9kfXBYbWJJfm5UjnxgqZh469Opn3xjMycnMisnLCgl" +
            "KSQkJiEhIx4fIh4dIR0cHRoZIhwXalU/fWNKWkEnblY9cllBdl5GdVtGdlhGcU5BbEI6bUA6bTk3ZC4wWSgsTSEkQBodNxccLxYZ" +
            "KBMYIxETIRAQHxIQHRIQHRMSHRMSGxIQHhMSHhIQHQ8QHRAPHQ8NHQ8NIRIPJhIQKxQUMxUXPxseTiIlYSktdC0veiwrdykocikn" +
            "bjAodEQ0f15HfmFJc1g7n4JdpYZffGRMNCcgOzEpOjIrPTUtQzgwST81S0Q4V00+al1VfWpc5MiX6M+X4siR3sKM3cCK2LuF1LeB" +
            "0LN9zbB6yax3x6t1zLqMybeKfXBVf3VZioBkXFI9gXZbh3tgaVxGfW1TjHtdopFx5M6l0q2FTTo0MywnMColLSglKyclJyQiJiIg" +
            "JB8fHhoaQDIngWdLeWBIYEcwcVhCcFhBb1NCZ0E6XzIxXSsuZjI1aDU4WS0vQB4gLBYXIhQUHhIQHhMTHxMUIBUVHxYWIhcYIRkX" +
            "JBsZJB0bJB0bJB0bJR0bJh4bJR0ZJR0ZJBsXJBsXKR0ZKR0ZJxkXJRcWJRcWJhcWKhcXMhkcSx4iZSgrfjE0fi8yaiMiVCAaXTkq" +
            "eF1FjHFRlnhRgWhQMSQgOzIqPzUtQzgwST00TEE3TkQ5V0xBa2BYm4Jr7dGa4ceQ4MON3L+J2byF1biC0bR+zrF7y654yKt1xKhy" +
            "y7iLzbqMhnpcfHFWioBjYVc/eW5VkIVpZFlEfG9UiXhcnIxs4suk3ruMjXBaNispMywnMisnMSsnLionKiYjJiMhIBwbSjsudl1E" +
            "cltFZk46XkQ1WDUtVysqWCYqXiovWiwwTSgrRCksNiMiKRoZIhkXIRkXJBkXIhkXJBsZJRwbJBwZJRwbJh4cJx8dKCAdLSUgLSUf" +
            "LSUfMCcgLiUfLSUfLyQeMSQgNCYhNCYhNCciMyYjMyYjMCIgMCIfLh8eLx4eNx4gRR4gYicrejQ2dDEyZS4qbUY5eVlDpIVes5Rr" +
            "SjouPTMrQjcvRToxTEE3TkM5Ukc6YVVLbFtVxaaB58qS3sGK27+I2buF1riC0rR9z7F7za95yax2xqlzvqRzyreJz72PkIRjd21S" +
            "iX9iZVtDcGVMl4xwYFVAe25Uh3dZl4dn4Mqi17WF0bGKTDk0Ni8rNC0qMysnMiwpLionKickIx8dSDksdl1FZ1I9Ykg6TywmTiMk" +
            "WiouWSkuRiAkOR8iNiUmOSwtNisnLSMeKiAdKiAfLCEfKh8dKx8eKh4dLCEdMCgiOCwnOSwnPDEqRjszSD01PzQsQDUsSz8yRjkw" +
            "QTUsNCUgNiUgNiUgNiciMSQgMSQjMiYjNiokOiwnOy4oOSsmNyUiOyMiTSUkai8vdjMzcTEuaC8nfFM8yKd4emNIOzApQjcuQjcu" +
            "Rzw0UEU7Vkk+aFtShWpa58iV3cGI2byD17qC1LZ/0bN8z7F5za93y612x6lzwaRu28icx7WIzryOnI9rc2lOiX9haV5GZlxEm5Fz" +
            "XlI+empSg3JWkYFg28ee0bKB7M6djnNeNiwpNC0pNC0pNCwpMy0qLikmJyIfZVNBhG1UYEY3US0nUicmWCsuTCQqPB8jNyIlNScl" +
            "NywqOzIwNy8rKyIbJx0ZJxwZKR4cKx8eLB8fLCEdNCkkOCwnPjIsPDApPDApRz01Rjw1PjYuRDoxV0k8WUxAT0I4NykiNyUiNiUg" +
            "OCUhMiIfJhkXHhUTHxcSJx4WMiYfPTApPjIrNichOSMdSSclYiwqfjY2jDo6bispoXdbo4hnOi4kQjctQTYuRjkzUUY7Xk9DalZM" +
            "uZl46MqS2b2E1riB07V+0bN7zrB4zK53y611yKpzwaNtxq184dWqx7SHzLqKqJtzcGhOiH5hcGZNXlQ/n5V2YVVCd2lTf3BUjn1b" +
            "1cOZz7GB4saV2r2SUz81NC0pNC0pNC0pNS4qMywpNCokcFtFZkw4Ui0nVCkpVikrRB8lNx8iNSMlNicnOS4pOjIuOzMxLSUgIBcU" +
            "IhcVJRwbKR4dKx8eKyAeLSAgLiQiMCcjNSolOS4oQDUuT0c/UEY+RDoyPzcvQDgvQDYuPTIqNiciNiciOywoPy4rPC40OCw3JBkc" +
            "HRQQHxcSKiEaOC4nRDkxQTUsNyshQDAoVDcwajs1iDs5o0JEhD02p4VnSDksPzMqQjcuS0A2VEg6ZVZIfF1J4r6N3sCI1riA1LZ+" +
            "0bJ7zrB4zK52yqx0yKpyxadwvaBq1sSYzr+UxrOGy7iKtaR7cWdNhXtgd21VV003nJJ0ZVlFdGhRfW1SinpYz76V0rOE3cCR69Kg" +
            "pIdqOS4pNi8pNC0pNi0pNi0qRTYucVlDXzksXi4sVCgqQx8jNyAjMiIjMyYkNy4qODEsOjItODAuLSUjJh4bJx4dJx4dJR0cJBwb" +
            "JB0bJR4cIx0bIhwbIhwcJiEhKSQjNjAsPzgzPDUvNS8rMSsmMSwmMSwmNC4oNS8oPjcwSUFAbGdsiIeKaGdwVFJWSERFQTs5SEE7" +
            "RT03QDYtPjMpRTkvVUM3Zk0+eFBDjD86sERCr25YmIBmPS4mRzkwUUU6W00/alVHtY5p58iO2LqB07V90rJ70LF5zK52yqxzyKpy" +
            "xqhwwaNrw6p52Mie1cSaxbOGybaJvqyCc2hOgnheem9XUkg1mY9yal9HbmNLe2xShXdXybiT1biJ276O48qZ48mYblVHOzEsNi0p" +
            "Ny4qMiooU0E4dVJAbz0yYC0rRCIhOyYkNiclNCclMSUiNCwnNC0nOjItOjIwMCcmJx8dIRkXGxQSGhMQGhMQHBUUHRQTIhkXJx4e" +
            "LSIjLyIkMSQmNCUnNScnNCYmMiUlMiYmMiYmMSUkMCMgKh8YJBkTIBUQJBkSIhkRLiYfOzMuRT07V09NaGFcbGZfa2JXYFZKWU5A" +
            "VEU4TTosXEM1c0s9kUM7u1BF3bCKd2lTRDYsWEo9YlFFgWJN48CI3L+C1bZ+0rJ6z7B3za5zyqtxx6luxadtw6VuvJ5o08CU0sGX" +
            "7OG4xLGEx7SGxLKHeG1TfXNbeG1WT0UyjoNobGJMYlhEeGpQfnFTv7KO2LuN17uL4MiX5M2ayayDXEU7QjgzNCwpMSknblVIjFlI" +
            "cDErTCMfQy0oMiQgMCMgMycjNSsmMysmMywmNC0pNi0qMSknLiYkLSYkNiwrPjMxQjQzSDc5TDk6WEJAbE5MdVVQeVdReFdTdVJS" +
            "c1JRc1NSclJQc1JQclFPcFFNcFJNcFFLdFNJc1NIcVJLZEtFW0I8Ujw1TDcwRTMtTDszWEc6YE4/aFdIdGNTf21ZjXpjlIFnkXpf" +
            "j3BXrVlF1oxio5FuSjktYU9CaFRIt5Nr5ceI2Lt+1LR90LF4za5zyqtwx6htxKZswaNrvp9pwKd218ad28uk5tSqw7CDxbKFyLWJ" +
            "f3RZdmxXf3VfTkQzfXNacGdSVk48cmdMdmpPtKeG2L+T1LeH3saW38eV5cyZu5x2fGheOjAvPTEupIl3m1pIkWFchW5fc2JTZFhM" +
            "T0U+ST83RDkyOzErODAqOjMuPDUyNC0qMCYkLCQiMCYlNCcnNicnQjAxSzY1VTw6clJPflhUgVtWgFlWfFVUfFVUfVVVfVZVf1hV" +
            "gFlVe1dTeVdSeFdRf1tShGBXhWBWhGBXh2FYiWVYjGlZiGhVhWZRgWNOfmJMd15JW0c3WUQ1bFdGk39nv6+M1syh7tiu2594fWNN" +
            "UT4yZVFFjW9Y48OJ3cCC17h+07R5z7B1y6xxyapuxaZrwaNrv6FpuZtlz7yQ0sGX59ewz7B8w7CDxbOGyriLhXpfZV5NdW1aSUIx" +
            "bWVQeXBcS0Q0a2BJcGRPqJ2A28OX0bSC3MWU3saV3saU48qW0LaMd2VXQTIvm3lhtXVl3se4s6KFdWdWTUA2Jx4cPDApRzkyPzQs" +
            "ODApNy4qMismLCMgJBwbJBsZJRwbLCEgMiQiPCsqSDIzTzc1bE1Lg1xZhVxYiF5ah11Zhl1ahFtYhFtYh15ah19bglxZeVdSd1ZQ" +
            "eFdQd1dQdVVOe1pSgl9WhmNXimpajGxXlXRanXtgn3thlXVaX0c2Qi4iMSAWMiIaOigdTjwpjF9IqGVSRzUsWEY5gWVS1LF/48SF" +
            "3L2A1rd70bJ2za5yyqtvx6htw6Vqv6Fpu51kvKJw1MKY2cyi3MidzKRrxLGExbKGzLmOkYZpVk9CYVtKRj8uXVZCfnVhPDcqXFVB" +
            "WU8+lIlx4MiczrB+2sGQ3cWU3MST3cWT4MiU28GVdGBRdFpSomNUXSwcVDwtSjgsbl9PQDIsTTw0WEY7PzMrOS4oOC4oNColMCcl" +
            "MSUkLSIgLyIiNicoOiwqQzAuUDk5Wj8+dFFTg11bh11Xj2JckWRdkmVgjmNdj2RgjWNfiWJfgFxadlVSak1KYkZDXUNAXkRAZEpG" +
            "Z0xHcVRNfF1Sg2RUknJcooBnqoduooFobVI9WkQ1RjMmTzsuV0I1RTEmaTotl1FDPzQpblRDzKd44sKD3b6A3Lp+1bV6z7F0zK1x" +
            "yapuxaZrwaNpvZ9nt5hfzLaH0L6U5dWuzq99yqJkw6+ExLGGy7iMnZFwTkg5ZF5MRD0tS0Qya2JPMy4kU0w8QTssdGtY4Myhyqx7" +
            "1r2M2sKR28OS3MST3MSR38aS1b2Rc1pPkllQZjs1WkU7W0g7ZlRFUD8yaVVIZVJETz00VEA5WkQ9XEQ+WkE7WEA6VDw4RTEvQS4u" +
            "RjEvUjs4YkhFaUpJdVJTfFdUhlxXkWNck2VelGZelmhhlGdfi2Faglxac1NQY0RDUDQzUzk3Ujs4TDczTTk1UTw4Vj05ZElDc1dL" +
            "h2lVpoVstJZ8sZF4e11JVEAvTjstaVFAknVaelpDlFpEnWNOZU49yqV348OD3rx+3rx+3Lp817R5z7B0y6xwx6htw6RqvqFnupxj" +
            "uqBr0r+V18ed3MaZyKFnzaNhwrCFxLKHx7WJr593k4pog3xgRD4vODMnTkk9JiMcYVhIW1E/YVdF4M2kyKp61LqK1r+O2sKR3MST" +
            "2sKQ2cGO3saR1L6Pn3ZjjFxRZU1BeWVXWkg7STcrg25ddl5Qa1NHc1hNfF5TfV5TeltRdVlOclZPbVNOZUtJYklGY0lGZUpIbU1M" +
            "dVJRgFhUiV5YkWNclGZfl2pgmmxjlWhfiF5VelNPdVJOc1NQc1dVdltaa1NQW0ZCVkI+V0Q/YElDcVhPgGZYlHljpohvv6KHvp6F" +
            "g2VRUTwsTzstaVFBoYFhv5dutoNat4pj1bJ/48OD3b1/3rx+3bt92rh61bV4z7ByyqtvxqdswaNpvZ9ntphfyrSFz72T4dCmy6t1" +
            "yaBhy6NgwrCFxLKHxrOIy7uPyL6TlIxrQj4yKicfOjUtIBwVf3NYu6uGppp528qjx6h50biJ1L6N28SS2sKR17+O17+N28SR28OP" +
            "3saUyaSBmHtlfWlZWEY6TTsvmIBri3Nie2JUelxQfF1Te1xSclZLak9IZEpGYEdFYEdFYEdFYkhGY0dGZEdFdVRRhF1Zi2BZj2Jb" +
            "k2Vfmm1knG5kmGpgk2Zbg1tThmNbg2JbcVBKZ0pEWkE8Ujw4Tzo2UT04VkA6YklBdlxPoodvvJ6Cx6mPx6iNjGxWVj8wRzQoY04/" +
            "iGtPwpts0alx4b6C48KE3rx+3bt93Lp83Lp82rh61bR2zq9yyapuxaZrwKJnupxjuZ9q0sCV1sWa2sGRxZ9gyaFgz6VhwrCFxLKH" +
            "xLKH1MictKqDjodqNzQrJCAaJiQdPTgsp5p03NGm3tKn4dCpxah70LeK1L6P2cOS2MCP1b6N1b6M1r6L2cGP482a4MSYlHpiZVJC" +
            "TTsvYUw/k3ppjndmjXVkgGBRfFtPbU5FXEE6TDcySTU1SDQ1VD8/Vz89VDo4XUJBaExJcFFOflpWhF1Xg1lTg1hUi2FalWpgnnBm" +
            "m25kj2ZcjGVbhF1Vf1tVd1hRcFJMb1NNdFlSelxUfFxSgWFVhGhXmHtkyKqQvaCGxqiNkHBaVUAzRzQqWkU3dVtEpoJY2rV66MmK" +
            "2rl73bt92rl73bt92rl72Ld507N1za5xyaptxKVpvqBmtplgyLSF0L6T4c6jyqpyxp9ezqRh0alkwrGFxLKHx7aL1cyhq6B6enJb" +
            "LSgiIh4ZHRoXcmtVwreQ6uG4v7ON1sajx6t9zreI1L2Q18GS0r6N0b2L07yK2cGO3cWS0beJnoRlalVFVEI0Tz0wcltOe2JVinJj" +
            "lXtrgmFQb01BWDs0WkI+ZFFOQjY0LSIhRzk5bVlZXkVDWT48Y0dDbFBLcFFLcVBKdlJNc09LeVdRiWNbk2thkWlfjWZcglxUfVdT" +
            "b09LY0hDZEpFbVJMd1tUh2ZdlnBkoHlopYFqrotww6KFtpiAp4x3nX9sOygcRzQoTTkqemBGl3VQx6Bp376B0bBy3Lp82rl72rl7" +
            "2rh617V30rJ0za5wyKlswqNpvJ5kuZ9p08GW18ab2MCRxaBhyaBgz6Zi1atlxLKHwrCG0caaxLyUqqB8XFJCKyYgHhwXLCgioZd2" +
            "2dCp7OW8j4BmzsCjx61+zbWG1L6P18GS0ryL0LqI1sCO3MSSzbWDs5lvg2tSXko9U0E0RTMnb1tQclpOiHBjgWVWfFpLaEc8Vzkz" +
            "ZEpHY09MLSMfMywqKyAgZ1NScFhWX0Q/ZUlFaU1JfmZlc1VPgWFZjGxmmHp1n394i2hfiWVegmBZdFFMZ0ZDXkJAZExKUD47PC0s" +
            "STczWEA7clJIlm9gtIxywZt9yKOEr5B2c1xPnINzaVJDh3NgalU+d1xBpYBYvJFc17N227t+3bt827h52rl62rh51LN1z65wy6xu" +
            "xadrv6FpuJpgybOD0sCV4c+ly6x2xp9ey6Jg0Kdk16xmxLKIwrKI2tOptKuFmI9xSj0yLCcgGhYTVE8+ubKM6+W94dqyZlpGyL6j" +
            "y7KEzbSF1b+T18GV072O0buL18GP2sOS1ryMqI9ncFhAZlJCXEo9Z1RKlIF0hm9jl4BxhGVYfl1PdFBFakZAYkE9VTs4NyomNSon" +
            "NScpV0FBYUdDYEU/aU1Ia09Ngm1xbUxFa0U7c0g7eExAgVhQg2BZhWVeeVhTcU9KZERAbFVQaFdTNSklOCwpRjczemdiZk1Gb09F" +
            "mnFfxZ2AzqaHqopwVEA3knlnX0o5d2RScVxGd1xBrIVXxJhd17N14L+C3bp72rh32rh317Z30bFxzKxuyKlrxKVpvZ9kuZ9p08GV" +
            "18ab2MGRxaBix59fzKRh0Khk1qtmwrCGzMGY0MqirKWAeG5WQTYsKyUeGBYTgnxjzMWf7+rC29KrYldFv7ed0LeMzLSG07+T2MKW" +
            "1sCS1sCS2MSTy7WEzrWGq5Jrl39giXZgWUc5c19Poo18oIt6pIl5imhahGBTgFhMfVRKeVBKaUZCYUVDYkhGZEpIYEZFZ01Ka1JO" +
            "aU1JbFBOg2lsakM7eFBFg1hOhFlRglpRgFxVhGRedVVPcVdQZFBHZldNXldMOzQtPzUwRDUweWRcc1dPdFNIiWFUsolwzaeGvpp8" +
            "YUs8noBoSzcnOyweSzcngWNEsYhWwZhc1rFx371/3bp72rh32Ld21bR2z69wyatrx6hqw6RpuZthybKB0b+U4M6iyap0xZ9gyqJi" +
            "zqZjz6dj06hiv7KI3NWsurSOpZ98XVA7PTIoJiAZMS0mqKF+4Nq17Oa9uK+PaV9OtKuU1bySzLOH18GV2cOX1sCU1sCT2MKT3seX" +
            "vqZ7sJdwsZp3cV1KbFhInohvsZ2Et6SLooRxjGlbiWFUh1xPg1dMgVZNfFNOdFFNbU1KZ0tJZEhHalJPblpTdFxXbFBNiG9xakQ5" +
            "flRKiFpUjGFeiWJefl1XiWxneWFZe4J0cG9ibGFVcHtoa4lyX2FTXUg/a09Fgl9UnXRomW9ipnppwJh7zKaGiWpSrYxxZU05TDgo" +
            "bFE1ontQv5RdyZ5ky6Nl2rp73Lp72Ld217V207J0zKxux6hrxKVqv6Fnup9o08CT18WZ2sOTxaBiyKBgzaVizqZjz6dk1apkxryV" +
            "3NewtK6LkIhrUUMwOzEmHhcSZWFOu7WP7+vE39ixoJV4dGpYqKGK2sOazLOH18OX2cOX18GV1b+T18GU28WX2MKT0ryNzraMrZR0" +
            "q5BxxK2Lu6ePzLuhnn5ujmhci2BUjF5QhVlOgFZNfFRNdU5Ib0xHa0hHZkZEdV1Xgm9nfWNcaU5MiHBxcEY2hFZLjl1WlWZjkmhm" +
            "f11YfmRdcGBVe3VpZVBIalVObWdaerCUfop0e11Rg2BUk2xfoHZnonhoqH5svJR50qyMmXhdupZ6cVI9a1A2pH9UxZpkvpNbyaFn" +
            "1bFx27t83Lx82Ld21bR2zq9xyaptxaZqwaNou51iyLF/08GU4s+kzK12x59hyqJiz6Zlz6dk0all1a1o3tmzx8OetbCQdGlRTT4u" +
            "NSsiJyEZmpZ60Muo8+/Jv7aWjYJpgHVjoJaB3cmkyrCG07+V1b+U1MCU07+U1cGV1sKU2cWX6NSn49Ciz7OLxqeB1sCZu6eRxbSj" +
            "pINzlWtdkWNUj19Si11QhFhOgFZNe1JKeFBKdU5KeVJOhF5XhmNZgF5Td1xXjHNxeUo7j1xPmWNZm2ZgnGtlh2FZf2RadGVXiIBx" +
            "fmdeeF5Yd21efqCAgnBgh2BWi2NYk2pdn3NlpnpprYRwwJh817KOrotsxKCCflpAl3BMu5Jfz6Vt0qxx1bJ04cCC2rl63bt83rx9" +
            "2Lh5za1vyKlsw6VpwKFmvJ9n1sOW2cec3MSTyKNkyqFiy6Jjz6Vk06xp06xp1a1p7ezGs7GPpJ6BX1A9STotKR8YSEM4s66P5uK/" +
            "7+rEpZt+h31niX9sk4l14dCtyq6F072T0r6U0r6U1MCW1cKX18SX2sea2saZ3suewqF8yqyG49KtvaaQqpCBooBwlmlalmVXkF9S" +
            "jF5Th1tQhVlPhFhPhFlQhltTjF5YjV9YjF9YiF5Vh2loknBtilJGnmNYpGlepWtjpW5kmmtij3FnhHBjlqCNk4V3jHJnhZF5gZ9+" +
            "h2hbjWRalWhennFlpXdnq3xss4hzxZ9/37uTvZh0zKeGk2tIonpStItZ3Lh84sGE3rx+371+3bt72rl62rh61LN1zKxux6hsw6Rp" +
            "vZ5jyrF/18WZ5NKmza1zy6JizaNjz6Vl0alo1a1r1a1r1a1r09GvtbOUh31iVEIyQzUrIBkVenVjw76e8e/N6OK7pp1+hX9nj4hz" +
            "h39t49e1yK6F0r6U0r6U0r6U1MCW18OZ2MSY2sea3Mmd4tCitI1vtZJ03s2quJ+Fj25boX1qlWpalmZXkmBTjl5Tjl1Tjl1Sj15T" +
            "kGBVkWBXj19Wj19XkGBZhlxTiWdkjl9Yml9UqWtfr3FlsHJpr3Jnq3ZrlXBnkXxwmquWmo59l35ykrGYjrSYk29jl2pgnG5lonNo" +
            "p3dprHxst4l0zKSC5sOawJx32raOm3NLo3pQyqRs4cCB48SF3bt83rx93Lx93bt72rh60rJ0yqttxqdrw6Rov6Fn2MWY28qe3saV" +
            "zKdqzqRkzqZm0atp1K5r1rBt1rBt169upKKAtbGSaltIUT8xOy4nLygipZ+F2ta48OzL4NqzrqWDhoBqmJF6fHVj5tu7ya+G1L6W" +
            "07+W07+W1sKZ2MSa2MWZ28ic3cug6Neqqn1po3tp5tu9t52CjmhWlGxclmtclmdYlGNVkmBTk2BWkV9VkV9Uk2FWlGFYk2FZkWBZ" +
            "kGBZh1xUgVpSj1tQp2hdsG9kuHhsuHtwtXhstX1vnW5kn42An5qJnX1wnnpun5qKoJaJn29onW5ln3BnoHBnpXRoqnlqtodwzaWF" +
            "2rWPzaqF4b2TnnVMsIdZ1rF24sKE6suM4cKD3b9+3b1+3Lp717Z50LBzyqttxaZqwKFlzLOA2sic59Wp0bJ5zqhpzqRk0Kpo1K5s" +
            "1a9t1rBt17Jv2bJxtLKRnZR4XUk6TjwyMSQgXldMubOU7OvQ5+PC2NGruK+Pg31onpiCdG5d5N2/ybCH1MCX1cGY1cKY1sSa18Sb" +
            "2ced2smf4dGm4MymjFlPlGlh5+DEuKCHlW1ci2NSlmtclmhYlGRWk2JUkmFWkV9VkWBVk2BXlmNblWJckWBZjF5Wd05HeU5GnmNY" +
            "sG9jtnVovn5ywYN4un1wvoJyonBioXpypIR6mWxioHFpoXBqpXFso3FrpHJqpHJqpXNpp3ZorHxrt4hyyqGEw5p93LeR4buRqHxT" +
            "wJNl27d84MCC38CB4MKD38GA3b1+2rp71bV4zq9yyapsxqZqwaNo28ea38+j4suZzqtt0atrz6dn0q1r1rFv1bBu2LFw2rRy2LFw" +
            "0M+tem5WV0M2RDcuKCAdkIp1y8ao8/PY4d+/0smlw7qYgn1poZyFcWpZ5N3Ay7KJ1cGY18Sb18Wc2MWd2cae2sig3Mui5dWq3caj" +
            "g1BJh1tY5uDIwqyVmG5dkWdWjmNUlWdYlGNYlGJXlGJYlGFYlGFZlGFZlWNakV9YjFxUfVJKcUZAlF5VqWpftXRouHZpunluv4B1" +
            "vH5yw4V4sHlslGJZpnhyqXx4pHNwom5ppHBqo3FqpXNrqHVsqXhsrX1stIVzvI54u451wZh72rWN5cCVt4dfvoxi48OH48SG4cKE" +
            "4MGD4MGC3r+A3Lp81bR3zq9yyqttxKRozbWC386i69qu1bZ+065u0Kpq0a1s17Jy17Ny1bJw2rR02rRz2bRznph5a1pIVkQ3Oi4p" +
            "Pzk0sKqQ4d3D7uzQ4Ny90MeizMOhg39rpKCKcWlX4tvAzbWM18OZ2Mag2sii2seh2sii2sqj386n6Neu5NKwo3dqpoR45eHLx7We" +
            "nXRjlmdXlGVWi1xQjl5TkF9UkWBXkmBYkmBYkV5VjlxSkV9XjFxTfE5GjVtTnGNZpGdcqmthtnVqu3pzuHdwuXpvxId5xop9oGth" +
            "k2BYp3h0rH15p3ZwpHJrpHJrp3RrqXhtrHtssoJwtYZ1tYdyu41zxZh61rCJ58GWq3FSsHRV5caK48aH48WH4sOF4cKE38GD27t9" +
            "1LR3z7Byyapuw6Vr3syf5NSp59Gg1rF1061t1a9u2bR02bV217N02LN13LZ22bR03Ld5h3xjY1FCU0Q4MCcjbmhdvLea8fHY5uTH" +
            "3tm61cyp1Muoh4NvoqCKbWhV29a+0biP18Sb2cmi2sqj28qj28uk3s6n4dGq6Ny15tW0s4x7rYl85+LOzLukontolWVWlmZYkmJU" +
            "jV1Si1tQilpPi1pQjVxSkF5TmWVbmGdeiFdPjFpRl2FXmmNZl2BWmmBYqGpisXJssHBqsXNnvYByx4p9woV6oWphnWZep3Nrr353" +
            "rHtzp3Ztp3ZsqXltq3psr39vr4Bus4Vxuotyxpd52LGK37SNnVxEsXVZ6cqR5siK5caI48SG4MOC3sGB2rt91LV4z7BzyKhs0LmH" +
            "4dSp79+03L2F2LNz0q5u17N027d427h62bV33Lh62rV13Lh64L2Ac2JRYlBDSz03MyknnJmCy8ms9PTb5eTJ3Ni82dOz2tGxjop0" +
            "n52JcWtY1NC51LqR2cae2s2l3c2m3c2m3s6o4tKs5Ney59y38+nF1r6qontw6eTRx7aeqYRulmRVl2VXlGNVlWNVlWNWlGJWk2FW" +
            "mGNYm2Vanmhem2ddj1xUkV5VlFxVgk9KhVNMlV1Um2FZoGVeqWtjr3FmrnFlsnRpwYN4t3pxn2VbpGxiomtgpG1kpXBnpXNqpXRq" +
            "qndrr3xtsoFwtYZxuotxxpd527OM2q6HwYdpyJVx7tKY6MuO5siL4sWF3sKC3L5/2bp91LV50LF0yKpw4dGk59uw7Nam2rd52rV0" +
            "1rJy2rZ43bt93bt+376A3rx+3Lh73rx/5MOFb1xNYE9CQDQvUktGs7GV4+PK6urR5uXN397C3tq93ti3lJB7mJeCdG1by8mz2MCY" +
            "3Mmh3c+p3s6p38+p4tKs5dWx59u37OK/9e/O59a9p4V35+LQxLKZsJJ5nW9dlmRWlmVWmWZXm2ZYmmVXnWdZomtdpm9gpW5hn2lf" +
            "kltTj1tSjFRPbjs8ckE/j1tQl2BWmGBXo2lhoWdgdj9DeEBGoWZfrXFonmRco2phpWxjpGxjpGxipG9mpnJoqnZqr3xssoFuuoly" +
            "wJB0x5d327CK3bCJzZp30KR68dme6s6Q58mL48WG38KD3L+A2bp+1LV6zq9z07yI5dqv8eS44cSL37p727d43rt937+B4cKE3b6B" +
            "58iL48SH3b2B5MWI58iNa1lJV0k/NiwphYBzv7qd9fXd5eTL5+fP5OTJ4N/C4dy8npqDkZB8eXBgw7+q28ej382m4tKs4tKt49Ou" +
            "5Ney59y46+G+7+jI9O7Q+vbdyrqn6uTRxrOauaCFpoBqm2tZl2VWm2ZXnWdZnWZZoGdapG1dp3BfpG1fn2lelV9VjlZPjVRPi1NQ" +
            "j1lTk11Ull9VmmNaoGdgn2dikVhZjlNWmmFboWpfomlhpGxipWxjpGxjpGxjo21kpnJnqnVpsHxrtYJuv410w5N1x5h326+KzZ96" +
            "ypx37NOf79ab6s6S5sqL5MaI4MOE3cCB2bt+1LV6za905NSn6t+27dqo4L+A37p5375+4cKD4sOF38GD4MKD4MOE38GD48WK58mO" +
            "6s2TZFJDTEE4PTUwqKOM0c2x8vLa6OfP6OjP7OzT5eTI5eDAqaWJjYt2f3ZjuLOg4c2q4s+n5tmz5diy5di059u46uC97ebG8uzO" +
            "9/LX+/vl+/zp4tfBwKiNuaCCspd8pHhmmGRVm2ZXnWdZn2dboWhbo2xcpW5dpG5eomxdnGVYlV9TilJMgkpHj1dRnGVcn2dfn2df" +
            "pG1mpW9rk1lXkFZSm2RdpnFmpnBnpm5lpm5lpm5lpWxkpm5lqXNnrHdosn5rt4Zwv41zw5N1x5l32a2Izp962rmR+eix7tid6dGW" +
            "5cyQ5MiL4cSG3cCD2bt/0rN31r+M6d+28+i95MiQ4r9/48CA5saI6MmL6MmL5ceK4sWH4sWI5smO6MqQ6MyS6s6WXVBCPjQvY11V" +
            "uLOW6enO6ejP6+vT5eXM7u7W6unO6OPDs62QiYRwhnxqrKeV48+s4M6o5tmy5tmz6d246uC97eTD8uzN9vHV+/nh/f7r///w1sSt" +
            "tZp8up+BuJ6Apn1plmNSmmRWnWdZnmhaoWhbo2xao2xcpG5dom1cnmhammRWlV9VkFlSmGBYoWphomtjoGlho21mpXBpm2JdmWRb" +
            "o29krHZpqnRqqXJop3BnqHFopm9lp3FnqXNnrXhosoFsuIhuw5N1w5NzyJl31KmE1aqD58qf+um079ym69Sb586T5cmO4sWI3sGE" +
            "2bt+0rR55Neq7uS88d+x5MOE5MOD68mK682P6cuN6cyP7NCW5cmP69GY6c+W6c2U6dCX69OaUUU8Ny4qko18wbyf9vbb5+bL6OnR" +
            "4uLG5+fO6OfM5uHCu7WXgHtmh4BsnpmF4s6r2sef4tKr49Ot5Ney6d+77ufG8uzN+PTZ+/nj/v/s/v/wzruirI9wuJ5/uqCBqIRr" +
            "mmlXlmNUm2VXnWZZoGlbo2xbpG1cpG1do21doWtcnWdZmWNWmWFYn2lepG1jomlhn2dfpG5lp3NqqXRrp3NoqnZqrnlsrnhqrXdp" +
            "qXNnqHFnqHJnqXJnqnRmq3hls4Jrvo5yxpZ1wpJxxpd10aaBvpltzbWJ+u248+Gr7dae6dCW58uQ4saJ28GD17l92sGO6+G29evC" +
            "6s2T68iI6siI7c6Q7dCU7M+V6s6V6tKZ89ym79mg6dKa7NWf7tqk9OGtRDoySEE9r6mT1dG28fHW6enQ4+TM4+PK5OTL5OPH496/" +
            "xL6feXVciIFskox33sun2cOd4NCp4NCq49Ou5Niz6d+87ufI8+7T+fXf/f7q/PzqxKyQo4Rlspd4wKaHsZJ1nnFelmRUmGZXnGZY" +
            "n2daoWpcomxcomxdoWtcoGpcn2lbnWdZn2lbo2xfpm5loWhgnWVcpW9mq3dsq3dqq3dqrXpsrnpsr3lrsXpsrnhpqHJlqHJlqXNn" +
            "q3Vlq3hks4Jrw5N2xpd1wpRyxJZyzKF75tau/vrN+/C+9+ax8dui7NSZ6cyS4saJ27+C1bd75dip8Oe+8+Cv6MWF782M79CQ9Nic" +
            "8dWa8Nef8Nii8Nqi8+Cq7Nij8d6p9eOv9eSv9eWwNSskcmtht7KW7e3U6enO6OjQ397G393F393D5ePH6OTFzcamdG9WiIJthX5q" +
            "3cml2MGZ3s2n3s6n4dGr5Ney59257OPE8evP9/Lb/Pvn+vnmv6OEooJjrpByxKqLuZt9onlkl2VWlmRVmmVXnGdZn2lboGpboGpc" +
            "oGlcn2lboGpcoWtdomxfo2pfomlfnWVbm2JZo21grXhsrnpurXpsrntsrnpsrnlqsHpqsHpqqnRmqXNkqnRlqnVjrntkt4dtxZV1" +
            "xpd1wpRxw5Vxy6B38OnC//7V/PHA+eiy8tyj7NSa6c2T4saJ2b2A2sGJ7eO39uzA7c+U7MmG79CQ9Nia8tid8tmf8duj9eKu9uSw" +
            "9OKt8uCs9uay9um09OOv9+e3MSkinJaEwLug9/jf6OfO49/J3Ni+29m/29e95+LF5uC/zcOedW1Xh39rfXNf2sOf1L2U3cqi3cuk" +
            "3s2m4tKs5Niz6d677+bG8uvP9vHZ+vjht5p7ooJispd4xqyNvaCCq4NtlmRVlGJTlmNVm2VYn2dboWtdoGpcoGpcoGpcoGpcpGxf" +
            "pWtgpmxhp2xhoGZbo2hdq3Rnsnxus39wsH1trntsrnprr3lqr3lpsHpqrnhnq3Zkq3hkq3pjsoFou4xuxZd1xZd1w5VyxZdyyp90" +
            "8uzF/fjO9+u38uGr7tig6dCW5smP4MOJ17p95dWk8Oe98t+u6seE8c+M9dmZ9t2e89qd+eWs9+az+u29+e29+/DB+e2+9ee19Oay" +
            "9Oaz9um6SUI9sauV19W98vLZ6OfQ19O72NO51NC01tGz8uvL7ebC0seid21Vgnpkc2lV1LyVz7eO2see28if28mj3cym4NCq49Ww" +
            "59u26+C98ObG+vXXvKKDnn5bup5+x6uNxKmLrYlwlmVUk2FSlWNUlmNVmWVZnGhanWlbnGhan2dboWtdoWZdoGBboF9bpWNdrG1l" +
            "rG9nq25mq25nsntut4R0sX5vrnprrnhqrnhpsHpqsHtprnpmrXpkrn1ltoZqwpRyxph2xph2w5Vyw5Vwx6J19/DH+e/A8uWv7tum" +
            "69Ob5s2T5MaM3L+C2cCH7eO39uu/6MuR78yI8tKO+dyb+N6h+OKm++m0/PDA/PHD/PXH+/HE++/C9uq99uq79Om6+u7BlZB/sauQ" +
            "7+/Y6+rQ4d/I0Myy0s2yzsir2tGv8OfC5+C60cWgem9Tf3VdbmNQzLONy7KJ1sKZ18Oa18Ob18Sb2sie3cuk4tGq5dWw6dy29u3K" +
            "0Lyan4BcvqGCyKyOyKyOsZBzmmtZk2FSk2FSlGNUk2JUkF9UiVlRi1pRlF5VlFpUjlFOjUpNi0hKi0VHkktKmFJTllJVllNYnFtb" +
            "r3hts4Bxq3dopnJkqHJjrnhpr3tprntoq3plsoFpuoxvxZd1xpl2x5p3w5Vxv5Fsy6qA+vPE9uay8N2n69Wf6M6W5ciO4MOG2Lt+" +
            "5NKj8ea79OGv7MmH89GN+dya992e+uSo/ey1/fG9/fbH/vjL/ffK+u/D+/XM+fDE+/LG9uu+9+y+z8qwvbig9/fh6ujQ1tC4z8iu" +
            "0Mesy8Kk3NOv7ufA1cqgzL+UfXJTfHJZaF1IxKuIx66F0ryU072U0b2T0r6T1cGV2MSZ28id38yj49Go7t665NOvqYtpvaCAyKyO" +
            "x62Pt5h6nG9ckmBRkmFSkWBSjFtQhFRLbD86YzMybDY1cjc3cTM0dDI1dTM4ejQ6hT5DhT5EgTxDg0BGgD5DhUhIl2BYlF5XkV5U" +
            "m2ZZpG9hrnlorn1or3xlt4ZtwJJ0yJp4x5l3xpl2wpVvvpBr172S+/C88d6o7dae6c+W5smP4sWK3MCC2L6G7OC09Oq+7M+T8M2I" +
            "9teS/OKh++Wn++iu/vXA/ffH/vrQ/fnP/vrR/PbO/fzX+/XP/PXN+O3C9uu9nJV5397G8fHY5+XMzMOpzcSqy8KlyL2d59238uvD" +
            "zsOXzLuPf3NSdmxSaFxDuaB6xKh+z7eNz7iO0LiN0LiN0rqL1L2O1cGU2cWZ38me49Cn7NmyuZ99up1+yq6Qyq6QuJp7nnVfkmJS" +
            "j19RjFtQillOiFhOiFdPgVBIgEdDgUE/fjg6ejQ3dzE1dTA1eDE5eDA5ezQ8gj1CfztAdTc6cDc4bjk3eEc/jVxRlmNWpnJgr39n" +
            "r35mvYtwwpNyypx6yZt5xJh0wZRuv5Rs6NGf9eOs7NSb6M6U5smO4sWI38KF2Ll94c2b8Oa79OOy58F678qC+duV/OOh/eqr/e+3" +
            "//nI//vN/v7X/v7Y/vzW/vzW/PbQ/fnS/vzV+/HH9Om8pJ+D9fXc8O/U2tW6xryfysGjxbqcyr6c8Oa/7OW8yLqOyreLgXVTa2NI" +
            "bWFIr5VywaN3zLOHzbSIzLOFzLOFzrWF0LeH0rqK1r6O2sKT3caa6NSpw6mHtpl5x6uMxaiIuZx7ontkkGJRilpOiFhNilpOilpP" +
            "jl1QlWNVlmBWlFNPlkxLmE5PmU5PjkZJikFGkkZNnlNZoFdan1taoGJdnWhgmWhfkmJYjl5RkmBTn2tZq3pir39mu4tuyJp4y598" +
            "yZ16w5ZxwJNtyKN3892k7dWa6MyS5MeM4cSH3cCD2rx/17mB6tqt9Oi87c6Q6r9y886D+dmS++Kf/u2v//a//fnI//vN/vnO/fvT" +
            "/v7Y/fvW+/XO/fbP+/TL+O7C9Om80tG29/fe7u3Sy8GjxrydxrqbwLKU0cOg7+W95961w7OHwa6CopRvkYpsiH1itJt3vqByya+A" +
            "ya+Byq5/y6+AzbGBz7OCz7WD07eH1rqK2MCR48yczrKKrpBvvKB/vaB/t5p5on5ljmFQh1hJhldIiFlLjFtQjFtPjl1SkWBVkllT" +
            "lVBQl05Pl1BQmU9Rl01Qm1BToFRaolpbp2ljrnlsq3pso3JnmmlelWRZlWNWmmhWpXRdsIBlwZRxy597zKB9yJx5vZBswJNu2rmH" +
            "8tme6MuQ5ceK4MOF3L6B2bp/17V63caT7uC18+Cx6sB47sJ19c+D+NiP/uqn//S3/vnE/vzN/vzN+/TH/vjP//vU/vrT/PfQ+vHI" +
            "+e7C9em99uq+9/fe8O/T6OTHwLWUyL2dw7OSva+N3M+p9+3G4tivvKp/uql+ycCX08+pxsCctJlvu5xvyKt8yax9yat8yqx9zK5+" +
            "zbB+zrF/0LOB1LeF1ryK3sSS2b+PsJJus5Vxt5l3uJl4pIJmkGVTiFlKhldJhlZLiVlOiVlOiVhOilpPilpPjFRPjVBMkFBOlVNS" +
            "l1JSllJSmFVUmltXnWZaoXBhoXBimmlemGdclmValWNWmWdXonFbsYJmwpZyzaF8zKB9xJdzuYtnw5hv58qQ7M+T58iK4sOF3r+B" +
            "2rl92bZ707N65dGj8eG27MyO7MBz8MR39M+C/N6W//Cu/vi9/ffB/v3O/v3O/vfJ/vfK/PXJ/fbN/fbP+e/G+O3C+e3A+e/C+vvj" +
            "7u3Q2M+xvrCOx7uYv66LwbGN3c+o59y01MqetKN3vK+E08+m3dy1xryVpIVYuJprx6p5yKt6yKp6yat7yqx7yqx7zK58zbB+0bOB" +
            "1biF2b2K4MORvaB4r5BssJFvtpd1poRnkWhUh1hJh1dKiFlNiFlNiFhNh1dMh1dMhlZLhlVLiFVMiVJKilBKjFFMiU5KilFLjFdO" +
            "jVtQkF9Sk2JWlGNXlmVZlWRWk2JUmGZWoXFcsoNmwpVxzKB7x5t2v5JtuYpm0ax9682S5MWH4sOF3r+B3Lx+2rd71bJ12LyE6dap" +
            "8dqp5bpw6r1t9Mh6+daJ/eSb//Kv/vi6/fvD/fbD/vfH/vjJ/fbI/vXI+e/E/ffO//bO9uq98+a58+a59PXZ7ezPv7KPwK+LxraQ" +
            "uqqBxraO4tSt3NKpw7yMr51xxLqQ2Nav4OC5s6aBnH5TuJlqxad0xqh2x6h3yKl1yKl1yap1yqx4zK17z7B80rR+1LaB272I17mI" +
            "spNvro9rs5RyqotplG1XhldIhlZKiFhMiFhNiFhNiFhMh1hKh1dJhlVKh1RKhlNHhVBHh1RLiFVNiFVOiVdOjFtQjl1TkF5UkmFT" +
            "lGNUk2JUlGNVmGZWpHRftIVmw5Zyx5t2wJRuvI9pv5Rr48CK5sWF4cGB4L+A3rt927d717V30K9y4MiW69is6MaJ6r1v8cRy9sp4" +
            "+9eJ/+uj//Ku//Wy//W4/vS8/vjG//nK/fTH/PLF++/D+OzA/PHI9+q+8+a48uK17OvO5N++tKF5vq2DxLSKtah9zr+UyLqPy8eW" +
            "ycqSsJ5wzcef3dy23t24nIlnm35UtpdoxKVyxqd0xqhzx6lyx6hyyalyyqp0y6x2zq950bF71LR+17mC3b+Hw6R6q4xosJFtro5s" +
            "nHddhVdHh1dJh1hKiFlLiFhNiFlKiFhKiVlKh1VIhVJGhlNHhFBFhVBIh1RMiVZOjFpRjl1Tj15UkF5UkmFUk2JUk2JUlGNUmGdW" +
            "pnZeu41rw5dyw5dxvZBovJBo17N95cSC4L153rt43Ll42rZ317N20q5u07R45NCi7NSi3bFq6rhp9MZ09Mh0/uCR/++n//Ww//Cw" +
            "//Oy//K2//bD/fLE/PDD/O/D+Ou99ua3+em99um88+O28uKz7evO08Wgs59zuah8vq6CuK6A08ec1smetLJ7y8+Ss6J219Wv4uK/" +
            "2NSxh3JQmn9WtpZnwaNwxadyxqdyxqZxx6dwyKhwyKlwyqpzza12z6940bF51bV92LmA2bqEspJtqopnrYxpn3tdhlpIh1dIh1lK" +
            "iVpLiVpLilpLi1pMjFtMjltOj1tOkVtQkVlQkVxUkF1VkF1Vk2BYk2BXkWBVkmFUkmFUk2JUlGNUl2dVnW5Xr39kvpBuwJRuvZFp" +
            "uo1n065648KA3rp23rh127Zz2LRy1bFx069uzKhm276J59Om4sKJ26pd6rhp9cdz+s96/+OR//Cn//Cr//Ct//S0/+6z/u22+ui3" +
            "+um6+ei69+a29OKv9OSy+Oe78+K18+Ky9fTWvquBtaJytaN1uKt6wLyHysGP1smcwbuGurB7v7SI3t655eXEycChemI/l3xSspNh" +
            "wKJuxqdxxqZwxqZvx6dvyKhty6huyqpvzKxyza510LF51bR617Z637+EyKmAoYBfqYhnpYNjjmVPh1hJiFlJilxMjFxNj15Pj15P" +
            "lF9QmmNVm2RXm2JZmWBYm2RcnWhgnmphnmphm2lemmlbmGdZlWVVlmVVl2ZVmmtVo3RatohovY9svpFpuoxlz6l55sWF3rp22rRx" +
            "2bRx1rNw1LBu0a1rz6lnzqpr4MeU58+d2q5r3qtd7Lpr9cd1+dF8/+eU/+6j/+2n//Gu/+2u/ems/Omt+eWv9uOv9uSx9uSy9OKt" +
            "8uCs8+Cv8+Gw8d6v6N65tJ5wtqJztKFyuK15wbyFubB7w7eGwLWCrZpqzcaf5OXD6OjIs6eJdV07lnxQsZJfvp9qxqZvxqZvxqZv" +
            "yKdtyqdty6htzKluz6xxzq5z0LF21rN42LV63b2C1LeMro1to4JhooBgl3FViV5KiFlKi1xNjl5PkmBRk2BSmmNVn2VZoGVboGdc" +
            "oGdfomtjpW9npHJopnJoo3FmoXBin3Bgm2xammtYm2xZnW9WqHlatohmvI5ru4xnyKBy5MaH3bd03LZz2bJw1rFu0bBt0a1qzqln" +
            "yKFg1LV85c2a4b6C2qda4q5d7Llp9cd0/9+I/+OQ/+aX/+mf/+6q/+mo/uep/ems+uOp+eKr9OCs9uOw8+Gs8d2p7dej79up8N2s" +
            "uaV7s51utKBws6Bwu7B7wrmCtKlxvbJ9ua14r5xt2dWx6OnJ5+bIkoNneGA+lntQsZFfvZ1oxqZvxqZvyaZtyqdtyqdty6htzKlu" +
            "z6twz65y0LB007J22LV53r6EyauCqIdoqolpoX1emnhZjmdOiVxLi1tMjV1OkV9Rk2BSmmNVnmVZn2VaoGdfn2dhoGpjo21kpG9l" +
            "pnJopXNpoXBin3Bgnm9enG1cnW9boXRZr4Jhs4ZjuIpnvpBo4L+E3bl027Vx2bJx17Fu1a9t0q1qz6pny6NhyaRl3MCM5sqW16pl" +
            "2qVY4q5f7rtp98l1/96J/+SR/uCO/+mf/+yo/+up/+ms/OWp+OCk+uKo8dmk9N2p8Nmk8Nej7taj7tim7tinspprtJ1stJ1stKBu" +
            "t6pyvbJ5sqRtwbZ/sZ9quql/4N+96urL3Nq9dWJEeWJAlXpQr49evZ1pxqZvx6ZvyaZsyaZsyqdsy6htzaltz6tuz65y0K9z07J1" +
            "1rN23buAxaZ/knBXoX1go4FgmnlXkW9SiWBMiFpKiVtLjVxOjl1Okl9RmGJVlmFXk15XjFpUi1lRkl9XnGhfoG5konBkoXFinm9f" +
            "nm9fnG1dnW9bpnher4NisoViuIlmyJtv5cGC3bdx27Vx17Fu1a9s0qxq0Kpozadlxp9d0K914siW3rl71aFU26ZX5bFi771r+cx3" +
            "/9yG/+aT/uCO/+mf/+qj/+uq++Om+N6j+N6j+d2k8tWg8tai8Nej7dSg79ej8Nmn8Nins5pltJtps5tpsp5ptahvuq51tqpxu6t0" +
            "rJZhyLyV5eXF6+vOzcirZ1I0eWJAlXpQro9dvJtox6ZwyaZvyaZsyaZry6dsy6hszalsz6tu0K1w0K9x1LFz17N03Ll+waF7lHBY" +
            "g1xIl3NXnHtbl3VYjGRPhFlIgldLglZKh1lMiFhNjFtSjVxVhVZPf1BIflBHh1dOkWBYl2Zbm2pcnm9fnm9fnm9fnG1cnXBbpHdd" +
            "q35hsIRjtIZlzKBu4Lx52rVu2bJv061q0atnz6pnzqZlyqJgxaBf2LqF5MeU06Ve1aBQ26dW5rJj7r1p/9eA/9yI/+GO/+KS/+WX" +
            "/+OZ/+ej+d+g+t6i+d2i9Nae8NKb8NOe8Nej8NSg7NOe8Nik79ilsppls5tns5tlsJxmuapxtqtxuaxzsp9mrpdi1M6q5+jJ7OzO" +
            "tKqOZVAxdl8/knhOrI1euplmyaZwyaZvyaZsyaZryqZry6dszalsz6tu0K1w0a5x1LBw1rJy3buCvZ56km1Wg1pJflVFjWhPlnRX" +
            "j2tRg1pJe1NHelFGflRKgFRMhVZPiFhRhVdPf1NLgFJKg1VMilpRjFxRkGJTlWdYmGtbmGpbm25cnXFcoHZepnphpXhcs4Vk0Kdz" +
            "2LNw0atm1K5r0atnz6dkzqRjy6JixJ5bzKls4MKP27d7zZpM1aFQ3alX5rJi8L9r/tR+/tWB/tWD/9yK/uCR/+KV/+2n/OOi++Gi" +
            "+d+i9die79GY8NOb89ah8NOe7tGc7tWg79ejsppls5tmsptls51muqpytqxwwrt/sJxjs51q3Nu56OjJ5+bIk4VpZlEzc149kHZM" +
            "rI1euZlmyqZwyaZtyaZsyqZsy6ZszKhszalsz6tu0a1w0a1w1LBw1rJw4MCIvJ13kWtVfVNDfVNEelFChV5KjmhThV5Ndk9DcUxB" +
            "dE9FelJJf1RMhFZPhVdQgVVNgFRLf1NJglZMhFlMhlpNiV5PjmFSj2JSl2pam29dmGxZl2lUo3Zcuoxq1q54061szadj0Kpnz6dk" +
            "y6NgyKBexp9cwp1a07V84cKMzJ9az5lK2aNQ469c6LRi8r9q+ct0+s96/NaB/9uK/+GR/NyP/+ad/OOi+Nyf89aa+Nug8NKZ8tSc" +
            "79Ga79Gc8NKd79Kd89eks5tms5xmsppktKBot6pwuLJ0vrl7sqFnvKp94eLC6OnK29e5cGFDalY3dF07jnVLqotduZZkyqdwyaZt" +
            "yaVsyqVry6drzKhrzahrz6tu0Kxv0a1w1LBw17Rx3sCKupp4km1VflREfVNEflRFelFCflZGgFlJeVJGcEtBbkpBcE1Ed1BIe1JL" +
            "flRNfVRMfVNLflNLfFJIe1JGgFZIhVpNiV9QjGJSkWRVjWBRjV9Ql2lVpnlfvo9r3rR+061szaVizqhjzaVix6BexJ5bwpxXyKRl" +
            "3b+I2LN3y5dN0p1N26VS4axZ67dj8sBq98py+tB8/9mH/dmJ/+OU/duP+9yV/OCe99mb8NGT+Nuf8dOZ89Wc8dOb7tCY8NOb79Gc" +
            "8NSdtZ5otJ1msZpitaNqt61xv7t8urN2r5xlyb6W5eXG6enKycOnXEgra1c3blk2jHRMqYpcupdlyqdwyaVsyaRryqVryqZqyqZq" +
            "zKhrzqpt0Ktu0a1v1LBv2rd617uQuZp7kWpSgFVEflRFflRFfVNFeE9EdU1Cdk9EcUxDbUlAbEhCbUlBcUpFbklCcUpDckpEdU1I" +
            "dEtFd09Ge1NJg1lOh11QhltPhFlOhltPj2JTnG1arH1jwZNr4riE1bBuzqhhzKRgy6NgxZ9cw51YwJpW0LB14MGLyZpVypVF055L" +
            "2qRQ4KxX7bll9sRt98ly/NF+/tiI+9eG/+CS/duQ99eR/N6b9deX8dKU+dyg9Nac8tSa89Wd7tCY79Ka79Ka8tafs59or5tjr5ti" +
            "tKhttK1uubV3vLZ5rZtk1tGq5ufH6unLta2RVkImaVU1aFQziHBJp4lctZRhx6Nrx6Jsx6JpyaRqyKVqyaVqy6Zqzals0Ktu0q5u" +
            "1rFx2LeDzrGOt5h4kGlRf1RCflRFf1VGfVNHelFGdk5DdU1DdE9EcUxDbklBa0Y+akM8akM8aUQ9a0U+bkdAcUlDdk9Ge1JJflRM" +
            "gFZNgldOhFlPi15TlGVWoHFdsYFmxplw4LaE2rR2zqljzadhyqJfxZ9bwZtXxKBf2bqC2bR4xJFGzJdG16JO4qxX5bBa7bll9sRu" +
            "9MVv+c57+tSC+9WG/dqM+9aM+tqT/N6Z9tiW89SW+tyg89Wb8tSa89Wc8tSc8dSb7tGa9dmiwbB6wrV/wbV8wrd9urF1ta1yv7h9" +
            "ua963t255ufG6OfIm5B1V0UoZ1U3XkwvgWlIo4Zas5NgxKFrw59nxJ9mxqFnxqJnyKFmyaRnzKdoz6pr0a1s17R3zKyAyKqHtpd3" +
            "jGVNfVNBflRFf1VHf1VJflNJeVBGdk5Fd09Hd09IdU1IdU5HdExGdU1Gdk5Id05Idk5IeVBKfVNLf1RMf1RMgFVNg1hPiF1SkGNU" +
            "mmpapXVgtIVmyZxz2q6B4rqE0qxpzqhlyaFew51Zv5lVzaxv3r+HzaFhx5NHzplH26VQ5a9a5K9Z7rtl9sRv88Jt9sp3+c9/+tSE" +
            "+tSH+tWK/duW99eS+NmX9tiZ+Nqe9Nec89Wb9Nac9def9tqh8tWg9tqj0MCM18qV0MSP2s2Z1sWR1cWR0MWO0s2g4uLB5+fH3Nq7" +
            "dGFFUD4iX1A2TD0lbVk+l3xUyat82sCR2LyK17qH1baB1LV/1LR+07R80rJ60rF31LN52rmFupt1xaeFsJBxh2BKfFJBflREf1VH" +
            "gFVJgVVLf1RLe1JKeVFIeVFIeE9HeFBJelFMe1JNfFJOfFNOelFNe1JNfVNNfVNLf1RMglZOhltRjmFUlGVXnm5bp3hftYdmyZx0" +
            "06Z84bmH2bRzzKRfx6Bdw51Ywp1a1rd72rZ6xpdQyJRH0JpJ3ahT4KpU5K5X7Llh8sBq88Jt98t598t8+NCB9c5/+9aK+NaP+deT" +
            "9tSQ9daU99mb8NKV9Nec8dOZ8tSb+N6l+eCn/eWrw7B2yLR8zruG2MGOzrJ9zbaAybeB2NKq4+LA6OnHxr2bVD4eQzIVUkMrQDEb" +
            "Uj8pgmhF4sib7dWo7tWn7tWn7dSk7dWl79en7ten7NWn7dWn7dWn0bSMrI1rw6aFpYVngVlGfVNBflREf1VHgFZIgFZKgFVLfVVL" +
            "elJJeVBHeE9GeFBIeFBKelFMelFMeVFMelFMelFMfFJNfVNLg1VOhVlPi15SjF9RlGVVn3BZq3tft4hmyZt2zqF42K2A5MCIy6Ng" +
            "yKBdwp1YzKlq27uAz6NgzJhOyZVI055O3adS4KpS6LJb67df8L1o8sFs98p49sp7+dGD8sp8+tWK+dSO+9eS89CM89GP+dqb8tKV" +
            "9dec8dOY8tSa99uj/OOq2sGOxK5xxK501LqE1rmD07V9ya1xxa5329av4+PB5+fDwLCKZEslaFY3c2RHa1g/VUAne2A92LeC2raA" +
            "27Z/3LiB4LyD47+I5MON6MmW7c6a38OY0rqXuJt7qIppwKWDnX1hgFdGflRDf1VFf1VHgFZIgFVLflVLflVLfFRLe1JJeVFHeVBJ" +
            "elFNeVFMelFNe1JNe1JNflRPgFVOglZPhVdPh1tOjF9QkWJSmWlVoXJZq3xfuYlnxplzy553zqB35L2N17J3x6JgxaFg17V52LN1" +
            "yZlQ0JxPzplM1qFR3KZS5K5X6LJb7bhh8b9q8cBr9sZ098t8+c+B9s+A/NaM+9eS+NON9dGM8s+L99iY9NWY8tSW9NWY9dec/N6l" +
            "3cGPgmg9xLBzybF33cCK272H1bZ9za5z0bmC3du05OTC4uG90ryQuaBzq5xysaZ/rJhzooRdt5dp1rJ82bJ52LB22rB03rR34LZ5" +
            "5buA68GH37uHf2dPuJ+EpolqqItsvaSDmXlggVhHflREf1REf1VGgFZIf1RKgFVMf1RNfVRMfFNMe1NKelFMe1FNe1JNe1JOe1JO" +
            "e1JOflNNgFVOglZOhlhNi11OkGFSl2hWnm5Xo3VbrH1etYdjwpRuyJt2yZt22a2G68uZ48WP3b+G2rl90aRgzptP0Z1Q055Q2aVU" +
            "26ZS5a9Y67Nc7rtl9MJt8b5q8sNw98t8+c1/+M2A/NaM99KJ+NON99SQ8s6L99iW9tiZ89SW9NWX+duf58qWiG5DbFMkzbd507mA" +
            "58qW3b+I1bZ70rF02saU3t664+PC4t251buLyrGBtqZ8uq2EuqJ50LCC3ryK3bqF4L2E4r2E58GE68GG7sSG8siM1beNgnFhUD4y" +
            "hGZQkXNXrJFxuqGDlHJcgFdGfVNDflREf1VGflRHflNJgFRLf1RPfFRPfVRNfFRNe1JNfFNOfFNOe1JOe1NOfFJNfVNMgVVNhVdO" +
            "iFpLkGFRlmZXnG1aoHJapHZcqHpdsIFgvo9sxJZyx5l10aOA5MGX1bmR1b2R4b6C0Z5W055S1aBS26ZV36lX3qhU5rBa6LJb8Lxm" +
            "8b5p8b9q9MRx9cl5+s5/9cl6+M6D98+F9M6F+tWR9dKO9NKP99mZ8dKS9tiY79CYknhKaFAhblUg17uB3b+H6MuX5ciR2rp+1rN0" +
            "3dGj4OG/4uPC4dew1LiGxa5+uql/v6+Gv6N617WF3r6M376I58SK58OI8MqN9c6R7sqTuKaMiYR3UklASTYrYkY2bE05mX5ls5p/" +
            "iWdSfFNCfFJBfVNDflRFf1RJf1RKf1RLflRNfVRPfVRPfFNOfFNOfFNOfFNOe1JNfFJNflJMflNMgFRNhlhMi1xMkGFRmWlYn3Bb" +
            "oXNbo3Vcp3perYBguIpnv5FtxZdyy5163LSRxq2SnY970K1416JX16FT2KRU36lX4KhW4atX5K5Y57Fa7rpi7rpk88Fs9cd19cl6" +
            "+c2A9sp99cqA+M6F8syD99KO9tOQ9NGQ+dqZ99iX9NaapIdVbFMgclkkmH1C2r6C4cSL6MqU5ceO2bl82Ld539iu4uLB4uHA3s6k" +
            "0LWAxK1+va2EwrCKxKd93LyK4MCL4sGJ7MiP7MiM882O+9OXqpiAb29pZWFWTEI4RjQsXUE1Y0Myc1JAoodxgVtJd049e1BAfVND" +
            "flRFgFVLf1RLf1RMfVRNfVRPfFNOfVRPfFNOfVRPe1JNelFMe1FMfFFLfVJLgFVMh1hKjF1NkGBQmGhWoHFcoXNao3VcqHtgrH9g" +
            "tIZku41pw5VxyZt306eHt6CKjIJ2n49406dn2aNU2qZV4KpY4qpW5a9a5K5Z6LJb7LZf7Llj9cNu9ch39ch5+Mx/+c2A9cp/+c+G" +
            "88yD882I8s6J99ST9dOR/t6cyq53dFklcVgilXs+ooVJ";

        public static void Show(string musicFileName)
        {
            Console.Clear();
            Console.CursorVisible = false;

            Process? music = StartMusic(musicFileName);

            try
            {
                PrintPortrait();
                Console.WriteLine();
                Console.WriteLine("Решетников Максим Вячеславович");
                Console.WriteLine("Группа 6103-090301D");
                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
                Console.ReadKey(true);
            }
            finally
            {
                StopMusic(music);
                Console.ResetColor();
                Console.Write("\x1b[0m");
                Console.CursorVisible = true;
            }
        }

        private static void PrintPortrait()
        {
            byte[] pixels = Convert.FromBase64String(PortraitPixelsBase64);

            // Символ ▀ рисует верхнюю половину своим цветом, а нижнюю — цветом фона.
            // Благодаря этому один символ показывает сразу два пикселя фотографии.
            for (int y = 0; y < PortraitHeight; y += 2)
            {
                StringBuilder line = new StringBuilder(PortraitWidth * 35);

                for (int x = 0; x < PortraitWidth; x++)
                {
                    int topIndex = (y * PortraitWidth + x) * 3;
                    int bottomIndex = ((y + 1) * PortraitWidth + x) * 3;

                    int topRed = pixels[topIndex];
                    int topGreen = pixels[topIndex + 1];
                    int topBlue = pixels[topIndex + 2];

                    int bottomRed = pixels[bottomIndex];
                    int bottomGreen = pixels[bottomIndex + 1];
                    int bottomBlue = pixels[bottomIndex + 2];

                    line.Append(
                        $"\x1b[38;2;{topRed};{topGreen};{topBlue}m"
                    );
                    line.Append(
                        $"\x1b[48;2;{bottomRed};{bottomGreen};{bottomBlue}m"
                    );
                    line.Append('▀');
                }

                line.Append("\x1b[0m");
                Console.WriteLine(line.ToString());
            }
        }

        private static Process? StartMusic(string fileName)
        {
            string projectPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                fileName
            );

            string applicationPath = Path.Combine(
                AppContext.BaseDirectory,
                fileName
            );

            string musicPath = File.Exists(projectPath)
                ? projectPath
                : applicationPath;

            if (!File.Exists(musicPath))
            {
                Console.WriteLine($"Музыкальный файл не найден: {fileName}");
                return null;
            }

            Process music = new Process();
            music.StartInfo.FileName = "/usr/bin/afplay";
            music.StartInfo.ArgumentList.Add(musicPath);
            music.StartInfo.UseShellExecute = false;
            music.StartInfo.CreateNoWindow = true;
            music.Start();

            return music;
        }

        private static void StopMusic(Process? music)
        {
            if (music == null)
            {
                return;
            }

            if (!music.HasExited)
            {
                music.Kill();
                music.WaitForExit();
            }

            music.Dispose();
        }
    }
}
