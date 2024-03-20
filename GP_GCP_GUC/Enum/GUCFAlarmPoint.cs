using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    public enum GUCFAlarmPoint
    {
        [PointInfo(Device.F, "2000")] 
        F000 = 2000,
        [PointInfo(Device.F, "2001")] 
        F001 = 2001,
        [PointInfo(Device.F, "2002")] 
        F002 = 2002,
        [PointInfo(Device.F, "2003")] 
        F003 = 2003,
        [PointInfo(Device.F, "2004")] 
        F004 = 2004,
        [PointInfo(Device.F, "2005")] 
        F005 = 2005,
        [PointInfo(Device.F, "2006")] 
        F006 = 2006,
        [PointInfo(Device.F, "2007")] 
        F007 = 2007,
        [PointInfo(Device.F, "2008")] 
        F008 = 2008,
        [PointInfo(Device.F, "2009")] 
        F009 = 2009,
        [PointInfo(Device.F, "2010")] 
        F010 = 2010,
        [PointInfo(Device.F, "2011")] 
        F011 = 2011,
        [PointInfo(Device.F, "2012")] 
        F012 = 2012,
        [PointInfo(Device.F, "2013")] 
        F013 = 2013,
        [PointInfo(Device.F, "2014")] 
        F014 = 2014,
        [PointInfo(Device.F, "2015")] 
        F015 = 2015,
        [PointInfo(Device.F, "2016")] 
        F016 = 2016,
        [PointInfo(Device.F, "2017")] 
        F017 = 2017,
        [PointInfo(Device.F, "2018")] 
        F018 = 2018,
        [PointInfo(Device.F, "2019")] 
        F019 = 2019,
        [PointInfo(Device.F, "2020")] 
        F020 = 2020,
        [PointInfo(Device.F, "2021")] 
        F021 = 2021,
        [PointInfo(Device.F, "2022")] 
        F022 = 2022,
        [PointInfo(Device.F, "2023")] 
        F023 = 2023,
        [PointInfo(Device.F, "2024")] 
        F024 = 2024,
        [PointInfo(Device.F, "2025")] 
        F025 = 2025,
        [PointInfo(Device.F, "2026")] 
        F026 = 2026,
        [PointInfo(Device.F, "2027")] 
        F027 = 2027,
        [PointInfo(Device.F, "2028")] 
        F028 = 2028,
        [PointInfo(Device.F, "2029")] 
        F029 = 2029,
        [PointInfo(Device.F, "2030")] 
        F030 = 2030,
        [PointInfo(Device.F, "2031")] 
        F031 = 2031,
        [PointInfo(Device.F, "2032")] 
        F032 = 2032,
        [PointInfo(Device.F, "2033")] 
        F033 = 2033,
        [PointInfo(Device.F, "2034")] 
        F034 = 2034,
        [PointInfo(Device.F, "2035")] 
        F035 = 2035,
        [PointInfo(Device.F, "2036")] 
        F036 = 2036,
        [PointInfo(Device.F, "2037")] 
        F037 = 2037,
        [PointInfo(Device.F, "2038")] 
        F038 = 2038,
        [PointInfo(Device.F, "2039")] 
        F039 = 2039,
        [PointInfo(Device.F, "2040")] 
        F040 = 2040,
        [PointInfo(Device.F, "2041")] 
        F041 = 2041,
        [PointInfo(Device.F, "2042")] 
        F042 = 2042,
        [PointInfo(Device.F, "2043")] 
        F043 = 2043,
        [PointInfo(Device.F, "2044")] 
        F044 = 2044,
        [PointInfo(Device.F, "2045")] 
        F045 = 2045,
        [PointInfo(Device.F, "2046")] 
        F046 = 2046,
        [PointInfo(Device.F, "2047")] 
        F047 = 2047,
        [PointInfo(Device.F, "2048")] 
        F048 = 2048,
        [PointInfo(Device.F, "2049")] 
        F049 = 2049,
        [PointInfo(Device.F, "2050")] 
        F050 = 2050,
        [PointInfo(Device.F, "2051")] 
        F051 = 2051,
        [PointInfo(Device.F, "2052")] 
        F052 = 2052,
        [PointInfo(Device.F, "2053")] 
        F053 = 2053,
        [PointInfo(Device.F, "2054")] 
        F054 = 2054,
        [PointInfo(Device.F, "2055")] 
        F055 = 2055,
        [PointInfo(Device.F, "2056")] 
        F056 = 2056,
        [PointInfo(Device.F, "2057")] 
        F057 = 2057,
        [PointInfo(Device.F, "2058")] 
        F058 = 2058,
        [PointInfo(Device.F, "2059")] 
        F059 = 2059,
        [PointInfo(Device.F, "2060")] 
        F060 = 2060,
        [PointInfo(Device.F, "2061")] 
        F061 = 2061,
        [PointInfo(Device.F, "2062")] 
        F062 = 2062,
        [PointInfo(Device.F, "2063")] 
        F063 = 2063,
        [PointInfo(Device.F, "2064")] 
        F064 = 2064,
        [PointInfo(Device.F, "2065")] 
        F065 = 2065,
        [PointInfo(Device.F, "2066")] 
        F066 = 2066,
        [PointInfo(Device.F, "2067")] 
        F067 = 2067,
        [PointInfo(Device.F, "2068")] 
        F068 = 2068,
        [PointInfo(Device.F, "2069")] 
        F069 = 2069,
        [PointInfo(Device.F, "2070")] 
        F070 = 2070,
        [PointInfo(Device.F, "2071")] 
        F071 = 2071,
        [PointInfo(Device.F, "2072")] 
        F072 = 2072,
        [PointInfo(Device.F, "2073")] 
        F073 = 2073,
        [PointInfo(Device.F, "2074")] 
        F074 = 2074,
        [PointInfo(Device.F, "2075")] 
        F075 = 2075,
        [PointInfo(Device.F, "2076")] 
        F076 = 2076,
        [PointInfo(Device.F, "2077")] 
        F077 = 2077,
        [PointInfo(Device.F, "2078")] 
        F078 = 2078,
        [PointInfo(Device.F, "2079")] 
        F079 = 2079,
        [PointInfo(Device.F, "2080")] 
        F080 = 2080,
        [PointInfo(Device.F, "2081")] 
        F081 = 2081,
        [PointInfo(Device.F, "2082")] 
        F082 = 2082,
        [PointInfo(Device.F, "2083")] 
        F083 = 2083,
        [PointInfo(Device.F, "2084")] 
        F084 = 2084,
        [PointInfo(Device.F, "2085")] 
        F085 = 2085,
        [PointInfo(Device.F, "2086")] 
        F086 = 2086,
        [PointInfo(Device.F, "2087")] 
        F087 = 2087,
        [PointInfo(Device.F, "2088")] 
        F088 = 2088,
        [PointInfo(Device.F, "2089")] 
        F089 = 2089,
        [PointInfo(Device.F, "2090")] 
        F090 = 2090,
        [PointInfo(Device.F, "2091")] 
        F091 = 2091,
        [PointInfo(Device.F, "2092")] 
        F092 = 2092,
        [PointInfo(Device.F, "2093")] 
        F093 = 2093,
        [PointInfo(Device.F, "2094")] 
        F094 = 2094,
        [PointInfo(Device.F, "2095")] 
        F095 = 2095,
        [PointInfo(Device.F, "2096")] 
        F096 = 2096,
        [PointInfo(Device.F, "2097")] 
        F097 = 2097,
        [PointInfo(Device.F, "2098")] 
        F098 = 2098,
        [PointInfo(Device.F, "2099")] 
        F099 = 2099,
        [PointInfo(Device.F, "2100")] 
        F100 = 2100,
        [PointInfo(Device.F, "2101")] 
        F101 = 2101,
        [PointInfo(Device.F, "2102")] 
        F102 = 2102,
        [PointInfo(Device.F, "2103")] 
        F103 = 2103,
        [PointInfo(Device.F, "2104")] 
        F104 = 2104,
        [PointInfo(Device.F, "2105")] 
        F105 = 2105,
        [PointInfo(Device.F, "2106")] 
        F106 = 2106,
        [PointInfo(Device.F, "2107")] 
        F107 = 2107,
        [PointInfo(Device.F, "2108")] 
        F108 = 2108,
        [PointInfo(Device.F, "2109")] 
        F109 = 2109,
        [PointInfo(Device.F, "2110")] 
        F110 = 2110,
        [PointInfo(Device.F, "2111")] 
        F111 = 2111,
        [PointInfo(Device.F, "2112")] 
        F112 = 2112,
        [PointInfo(Device.F, "2113")] 
        F113 = 2113,
        [PointInfo(Device.F, "2114")] 
        F114 = 2114,
        [PointInfo(Device.F, "2115")] 
        F115 = 2115,
        [PointInfo(Device.F, "2116")] 
        F116 = 2116,
        [PointInfo(Device.F, "2117")] 
        F117 = 2117,
        [PointInfo(Device.F, "2118")] 
        F118 = 2118,
        [PointInfo(Device.F, "2119")] 
        F119 = 2119,
        [PointInfo(Device.F, "2120")] 
        F120 = 2120,
        [PointInfo(Device.F, "2121")] 
        F121 = 2121,
        [PointInfo(Device.F, "2122")] 
        F122 = 2122,
        [PointInfo(Device.F, "2123")] 
        F123 = 2123,
        [PointInfo(Device.F, "2124")] 
        F124 = 2124,
        [PointInfo(Device.F, "2125")] 
        F125 = 2125,
        [PointInfo(Device.F, "2126")] 
        F126 = 2126,
        [PointInfo(Device.F, "2127")] 
        F127 = 2127,
        [PointInfo(Device.F, "2128")] 
        F128 = 2128,
        [PointInfo(Device.F, "2129")] 
        F129 = 2129,
        [PointInfo(Device.F, "2130")] 
        F130 = 2130,
        [PointInfo(Device.F, "2131")] 
        F131 = 2131,
        [PointInfo(Device.F, "2132")] 
        F132 = 2132,
        [PointInfo(Device.F, "2133")] 
        F133 = 2133,
        [PointInfo(Device.F, "2134")] 
        F134 = 2134,
        [PointInfo(Device.F, "2135")] 
        F135 = 2135,
        [PointInfo(Device.F, "2136")] 
        F136 = 2136,
        [PointInfo(Device.F, "2137")] 
        F137 = 2137,
        [PointInfo(Device.F, "2138")] 
        F138 = 2138,
        [PointInfo(Device.F, "2139")] 
        F139 = 2139,
        [PointInfo(Device.F, "2140")] 
        F140 = 2140,
        [PointInfo(Device.F, "2141")] 
        F141 = 2141,
        [PointInfo(Device.F, "2142")] 
        F142 = 2142,
        [PointInfo(Device.F, "2143")] 
        F143 = 2143,
        [PointInfo(Device.F, "2144")] 
        F144 = 2144,
        [PointInfo(Device.F, "2145")] 
        F145 = 2145,
        [PointInfo(Device.F, "2146")] 
        F146 = 2146,
        [PointInfo(Device.F, "2147")] 
        F147 = 2147,
        [PointInfo(Device.F, "2148")] 
        F148 = 2148,
        [PointInfo(Device.F, "2149")] 
        F149 = 2149,
        [PointInfo(Device.F, "2150")] 
        F150 = 2150,
        [PointInfo(Device.F, "2151")] 
        F151 = 2151,
        [PointInfo(Device.F, "2152")] 
        F152 = 2152,
        [PointInfo(Device.F, "2153")] 
        F153 = 2153,
        [PointInfo(Device.F, "2154")] 
        F154 = 2154,
        [PointInfo(Device.F, "2155")] 
        F155 = 2155,
        [PointInfo(Device.F, "2156")] 
        F156 = 2156,
        [PointInfo(Device.F, "2157")] 
        F157 = 2157,
        [PointInfo(Device.F, "2158")] 
        F158 = 2158,
        [PointInfo(Device.F, "2159")] 
        F159 = 2159,
        [PointInfo(Device.F, "2160")] 
        F160 = 2160,
        [PointInfo(Device.F, "2161")] 
        F161 = 2161,
        [PointInfo(Device.F, "2162")] 
        F162 = 2162,
        [PointInfo(Device.F, "2163")] 
        F163 = 2163,
        [PointInfo(Device.F, "2164")] 
        F164 = 2164,
        [PointInfo(Device.F, "2165")] 
        F165 = 2165,
        [PointInfo(Device.F, "2166")] 
        F166 = 2166,
        [PointInfo(Device.F, "2167")] 
        F167 = 2167,
        [PointInfo(Device.F, "2168")] 
        F168 = 2168,
        [PointInfo(Device.F, "2169")] 
        F169 = 2169,
        [PointInfo(Device.F, "2170")] 
        F170 = 2170,
        [PointInfo(Device.F, "2171")] 
        F171 = 2171,
        [PointInfo(Device.F, "2172")] 
        F172 = 2172,
        [PointInfo(Device.F, "2173")] 
        F173 = 2173,
        [PointInfo(Device.F, "2174")] 
        F174 = 2174,
        [PointInfo(Device.F, "2175")] 
        F175 = 2175,
        [PointInfo(Device.F, "2176")] 
        F176 = 2176,
        [PointInfo(Device.F, "2177")] 
        F177 = 2177,
        [PointInfo(Device.F, "2178")] 
        F178 = 2178,
        [PointInfo(Device.F, "2179")] 
        F179 = 2179,
        [PointInfo(Device.F, "2180")] 
        F180 = 2180,
        [PointInfo(Device.F, "2181")] 
        F181 = 2181,
        [PointInfo(Device.F, "2182")] 
        F182 = 2182,
        [PointInfo(Device.F, "2183")] 
        F183 = 2183,
        [PointInfo(Device.F, "2184")] 
        F184 = 2184,
        [PointInfo(Device.F, "2185")] 
        F185 = 2185,
        [PointInfo(Device.F, "2186")] 
        F186 = 2186,
        [PointInfo(Device.F, "2187")] 
        F187 = 2187,
        [PointInfo(Device.F, "2188")] 
        F188 = 2188,
        [PointInfo(Device.F, "2189")] 
        F189 = 2189,
        [PointInfo(Device.F, "2190")] 
        F190 = 2190,
        [PointInfo(Device.F, "2191")] 
        F191 = 2191,
        [PointInfo(Device.F, "2192")]
        F192 = 2192,
        [PointInfo(Device.F, "2193")]
        F193 = 2193,
        [PointInfo(Device.F, "2194")]
        F194 = 2194,
        [PointInfo(Device.F, "2195")]
        F195 = 2195,
        [PointInfo(Device.F, "2196")]
        F196 = 2196,
        [PointInfo(Device.F, "2197")]
        F197 = 2197,
        [PointInfo(Device.F, "2198")]
        F198 = 2198,
        [PointInfo(Device.F, "2199")]
        F199 = 2199,
        [PointInfo(Device.F, "2200")]
        F200 = 2200,
        [PointInfo(Device.F, "2201")]
        F201 = 2201,
        [PointInfo(Device.F, "2202")]
        F202 = 2202,
        [PointInfo(Device.F, "2203")]
        F203 = 2203,
        [PointInfo(Device.F, "2204")]
        F204 = 2204,
        [PointInfo(Device.F, "2205")]
        F205 = 2205,
        [PointInfo(Device.F, "2206")]
        F206 = 2206,
        [PointInfo(Device.F, "2207")]
        F207 = 2207,
        [PointInfo(Device.F, "2208")]
        F208 = 2208,
        [PointInfo(Device.F, "2209")]
        F209 = 2209,
        [PointInfo(Device.F, "2210")]
        F210 = 2210,
        [PointInfo(Device.F, "2211")]
        F211 = 2211,
        [PointInfo(Device.F, "2212")]
        F212 = 2212,
        [PointInfo(Device.F, "2213")]
        F213 = 2213,
        [PointInfo(Device.F, "2214")]
        F214 = 2214,
        [PointInfo(Device.F, "2215")]
        F215 = 2215,
        [PointInfo(Device.F, "2216")]
        F216 = 2216,
        [PointInfo(Device.F, "2217")]
        F217 = 2217,
        [PointInfo(Device.F, "2218")]
        F218 = 2218,
        [PointInfo(Device.F, "2219")]
        F219 = 2219,
        [PointInfo(Device.F, "2220")]
        F220 = 2220,
        [PointInfo(Device.F, "2221")]
        F221 = 2221,
        [PointInfo(Device.F, "2222")]
        F222 = 2222,
        [PointInfo(Device.F, "2223")]
        F223 = 2223,
        [PointInfo(Device.F, "2224")]
        F224 = 2224,
        [PointInfo(Device.F, "2225")]
        F225 = 2225,
        [PointInfo(Device.F, "2226")]
        F226 = 2226,
        [PointInfo(Device.F, "2227")]
        F227 = 2227,
        [PointInfo(Device.F, "2228")]
        F228 = 2228,
        [PointInfo(Device.F, "2229")]
        F229 = 2229,
        [PointInfo(Device.F, "2230")]
        F230 = 2230,
        [PointInfo(Device.F, "2231")]
        F231 = 2231,
        [PointInfo(Device.F, "2232")]
        F232 = 2232,
        [PointInfo(Device.F, "2233")]
        F233 = 2233,
        [PointInfo(Device.F, "2234")]
        F234 = 2234,
        [PointInfo(Device.F, "2235")]
        F235 = 2235,
        [PointInfo(Device.F, "2236")]
        F236 = 2236,
        [PointInfo(Device.F, "2237")]
        F237 = 2237,
        [PointInfo(Device.F, "2238")]
        F238 = 2238,
        [PointInfo(Device.F, "2239")]
        F239 = 2239,
        [PointInfo(Device.F, "2240")]
        F240 = 2240,
        [PointInfo(Device.F, "2241")]
        F241 = 2241,
        [PointInfo(Device.F, "2242")]
        F242 = 2242,
        [PointInfo(Device.F, "2243")]
        F243 = 2243,
        [PointInfo(Device.F, "2244")]
        F244 = 2244,
        [PointInfo(Device.F, "2245")]
        F245 = 2245,
        [PointInfo(Device.F, "2246")]
        F246 = 2246,
        [PointInfo(Device.F, "2247")]
        F247 = 2247,
        [PointInfo(Device.F, "2248")]
        F248 = 2248,
        [PointInfo(Device.F, "2249")]
        F249 = 2249,
        [PointInfo(Device.F, "2250")]
        F250 = 2250,
        [PointInfo(Device.F, "2251")]
        F251 = 2251,
        [PointInfo(Device.F, "2252")]
        F252 = 2252,
        [PointInfo(Device.F, "2253")]
        F253 = 2253,
        [PointInfo(Device.F, "2254")]
        F254 = 2254,
        [PointInfo(Device.F, "2255")]
        F255 = 2255,
        [PointInfo(Device.F, "2256")]
        F256 = 2256,
        [PointInfo(Device.F, "2257")]
        F257 = 2257,
        [PointInfo(Device.F, "2258")]
        F258 = 2258,
        [PointInfo(Device.F, "2259")]
        F259 = 2259,
        [PointInfo(Device.F, "2260")]
        F260 = 2260,
        [PointInfo(Device.F, "2261")]
        F261 = 2261,
        [PointInfo(Device.F, "2262")]
        F262 = 2262,
        [PointInfo(Device.F, "2263")]
        F263 = 2263,
        [PointInfo(Device.F, "2264")]
        F264 = 2264,
        [PointInfo(Device.F, "2265")]
        F265 = 2265,
        [PointInfo(Device.F, "2266")]
        F266 = 2266,
        [PointInfo(Device.F, "2267")]
        F267 = 2267,
        [PointInfo(Device.F, "2268")]
        F268 = 2268,
        [PointInfo(Device.F, "2269")]
        F269 = 2269,
        [PointInfo(Device.F, "2270")]
        F270 = 2270,
        [PointInfo(Device.F, "2271")]
        F271 = 2271,
        [PointInfo(Device.F, "2272")]
        F272 = 2272,
        [PointInfo(Device.F, "2273")]
        F273 = 2273,
        [PointInfo(Device.F, "2274")]
        F274 = 2274,
        [PointInfo(Device.F, "2275")]
        F275 = 2275,
        [PointInfo(Device.F, "2276")]
        F276 = 2276,
        [PointInfo(Device.F, "2277")]
        F277 = 2277,
        [PointInfo(Device.F, "2278")]
        F278 = 2278,
        [PointInfo(Device.F, "2279")]
        F279 = 2279,
        [PointInfo(Device.F, "2280")]
        F280 = 2280,
        [PointInfo(Device.F, "2281")]
        F281 = 2281,
        [PointInfo(Device.F, "2282")]
        F282 = 2282,
        [PointInfo(Device.F, "2283")]
        F283 = 2283,
        [PointInfo(Device.F, "2284")]
        F284 = 2284,
        [PointInfo(Device.F, "2285")]
        F285 = 2285,
        [PointInfo(Device.F, "2286")]
        F286 = 2286,
        [PointInfo(Device.F, "2287")]
        F287 = 2287,
        [PointInfo(Device.F, "2288")]
        F288 = 2288,
        [PointInfo(Device.F, "2289")]
        F289 = 2289,
        [PointInfo(Device.F, "2290")]
        F290 = 2290,
        [PointInfo(Device.F, "2291")]
        F291 = 2291,
        [PointInfo(Device.F, "2292")]
        F292 = 2292,
        [PointInfo(Device.F, "2293")]
        F293 = 2293,
        [PointInfo(Device.F, "2294")]
        F294 = 2294,
        [PointInfo(Device.F, "2295")]
        F295 = 2295,
        [PointInfo(Device.F, "2296")]
        F296 = 2296,
        [PointInfo(Device.F, "2297")]
        F297 = 2297,
        [PointInfo(Device.F, "2298")]
        F298 = 2298,
        [PointInfo(Device.F, "2299")]
        F299 = 2299,
        [PointInfo(Device.F, "2300")]
        F300 = 2300,
        [PointInfo(Device.F, "2301")]
        F301 = 2301,
        [PointInfo(Device.F, "2302")]
        F302 = 2302,
        [PointInfo(Device.F, "2303")]
        F303 = 2303,
        [PointInfo(Device.F, "2304")]
        F304 = 2304,
        [PointInfo(Device.F, "2305")]
        F305 = 2305,
        [PointInfo(Device.F, "2306")]
        F306 = 2306,
        [PointInfo(Device.F, "2307")]
        F307 = 2307,
        [PointInfo(Device.F, "2308")]
        F308 = 2308,
        [PointInfo(Device.F, "2309")]
        F309 = 2309,
        [PointInfo(Device.F, "2310")]
        F310 = 2310,
        [PointInfo(Device.F, "2311")]
        F311 = 2311,
        [PointInfo(Device.F, "2312")]
        F312 = 2312,
        [PointInfo(Device.F, "2313")]
        F313 = 2313,
        [PointInfo(Device.F, "2314")]
        F314 = 2314,
        [PointInfo(Device.F, "2315")]
        F315 = 2315,
        [PointInfo(Device.F, "2316")]
        F316 = 2316,
        [PointInfo(Device.F, "2317")]
        F317 = 2317,
        [PointInfo(Device.F, "2318")]
        F318 = 2318,
        [PointInfo(Device.F, "2319")]
        F319 = 2319,
        [PointInfo(Device.F, "2320")]
        F320 = 2320,
        [PointInfo(Device.F, "2321")]
        F321 = 2321,
        [PointInfo(Device.F, "2322")]
        F322 = 2322,
        [PointInfo(Device.F, "2323")]
        F323 = 2323,
        [PointInfo(Device.F, "2324")]
        F324 = 2324,
        [PointInfo(Device.F, "2325")]
        F325 = 2325,
        [PointInfo(Device.F, "2326")]
        F326 = 2326,
        [PointInfo(Device.F, "2327")]
        F327 = 2327,
        [PointInfo(Device.F, "2328")]
        F328 = 2328,
        [PointInfo(Device.F, "2329")]
        F329 = 2329,
        [PointInfo(Device.F, "2330")]
        F330 = 2330,
        [PointInfo(Device.F, "2331")]
        F331 = 2331,
        [PointInfo(Device.F, "2332")]
        F332 = 2332,
        [PointInfo(Device.F, "2333")]
        F333 = 2333,
        [PointInfo(Device.F, "2334")]
        F334 = 2334,
        [PointInfo(Device.F, "2335")]
        F335 = 2335,
        [PointInfo(Device.F, "2336")]
        F336 = 2336,
        [PointInfo(Device.F, "2337")]
        F337 = 2337,
        [PointInfo(Device.F, "2338")]
        F338 = 2338,
        [PointInfo(Device.F, "2339")]
        F339 = 2339,
        [PointInfo(Device.F, "2340")]
        F340 = 2340,
        [PointInfo(Device.F, "2341")]
        F341 = 2341,
        [PointInfo(Device.F, "2342")]
        F342 = 2342,
        [PointInfo(Device.F, "2343")]
        F343 = 2343,
        [PointInfo(Device.F, "2344")]
        F344 = 2344,
        [PointInfo(Device.F, "2345")]
        F345 = 2345,
        [PointInfo(Device.F, "2346")]
        F346 = 2346,
        [PointInfo(Device.F, "2347")]
        F347 = 2347,
        [PointInfo(Device.F, "2348")]
        F348 = 2348,
        [PointInfo(Device.F, "2349")]
        F349 = 2349,
        [PointInfo(Device.F, "2350")]
        F350 = 2350,
        [PointInfo(Device.F, "2351")]
        F351 = 2351,
        [PointInfo(Device.F, "2352")]
        F352 = 2352,
        [PointInfo(Device.F, "2353")]
        F353 = 2353,
        [PointInfo(Device.F, "2354")]
        F354 = 2354,
        [PointInfo(Device.F, "2355")]
        F355 = 2355,
        [PointInfo(Device.F, "2356")]
        F356 = 2356,
        [PointInfo(Device.F, "2357")]
        F357 = 2357,
        [PointInfo(Device.F, "2358")]
        F358 = 2358,
        [PointInfo(Device.F, "2359")]
        F359 = 2359,
        [PointInfo(Device.F, "2360")]
        F360 = 2360,
        [PointInfo(Device.F, "2361")]
        F361 = 2361,
        [PointInfo(Device.F, "2362")]
        F362 = 2362,
        [PointInfo(Device.F, "2363")]
        F363 = 2363,
        [PointInfo(Device.F, "2364")]
        F364 = 2364,
        [PointInfo(Device.F, "2365")]
        F365 = 2365,
        [PointInfo(Device.F, "2366")]
        F366 = 2366,
        [PointInfo(Device.F, "2367")]
        F367 = 2367,
        [PointInfo(Device.F, "2368")]
        F368 = 2368,
        [PointInfo(Device.F, "2369")]
        F369 = 2369,
        [PointInfo(Device.F, "2370")]
        F370 = 2370,
        [PointInfo(Device.F, "2371")]
        F371 = 2371,
        [PointInfo(Device.F, "2372")]
        F372 = 2372,
        [PointInfo(Device.F, "2373")]
        F373 = 2373,
        [PointInfo(Device.F, "2374")]
        F374 = 2374,
        [PointInfo(Device.F, "2375")]
        F375 = 2375,
        [PointInfo(Device.F, "2376")]
        F376 = 2376,
        [PointInfo(Device.F, "2377")]
        F377 = 2377,
        [PointInfo(Device.F, "2378")]
        F378 = 2378,
        [PointInfo(Device.F, "2379")]
        F379 = 2379,
        [PointInfo(Device.F, "2380")]
        F380 = 2380,
        [PointInfo(Device.F, "2381")]
        F381 = 2381,
        [PointInfo(Device.F, "2382")]
        F382 = 2382,
        [PointInfo(Device.F, "2383")]
        F383 = 2383,
        [PointInfo(Device.F, "2384")]
        F384 = 2384,
        [PointInfo(Device.F, "2385")]
        F385 = 2385,
        [PointInfo(Device.F, "2386")]
        F386 = 2386,
        [PointInfo(Device.F, "2387")]
        F387 = 2387,
        [PointInfo(Device.F, "2388")]
        F388 = 2388,
        [PointInfo(Device.F, "2389")]
        F389 = 2389,
        [PointInfo(Device.F, "2390")]
        F390 = 2390,
        [PointInfo(Device.F, "2391")]
        F391 = 2391,
        [PointInfo(Device.F, "2392")]
        F392 = 2392,
        [PointInfo(Device.F, "2393")]
        F393 = 2393,
        [PointInfo(Device.F, "2394")]
        F394 = 2394,
        [PointInfo(Device.F, "2395")]
        F395 = 2395,
        [PointInfo(Device.F, "2396")]
        F396 = 2396,
        [PointInfo(Device.F, "2397")]
        F397 = 2397,
        [PointInfo(Device.F, "2398")]
        F398 = 2398,
        [PointInfo(Device.F, "2399")]
        F399 = 2399,
        [PointInfo(Device.F, "2400")]
        F400 = 2400,
        [PointInfo(Device.F, "2401")]
        F401 = 2401,
        [PointInfo(Device.F, "2402")]
        F402 = 2402,
        [PointInfo(Device.F, "2403")]
        F403 = 2403,
        [PointInfo(Device.F, "2404")]
        F404 = 2404,
        [PointInfo(Device.F, "2405")]
        F405 = 2405,
        [PointInfo(Device.F, "2406")]
        F406 = 2406,
        [PointInfo(Device.F, "2407")]
        F407 = 2407,
        [PointInfo(Device.F, "2408")]
        F408 = 2408,
        [PointInfo(Device.F, "2409")]
        F409 = 2409,
        [PointInfo(Device.F, "2410")]
        F410 = 2410,
        [PointInfo(Device.F, "2411")]
        F411 = 2411,
        [PointInfo(Device.F, "2412")]
        F412 = 2412,
        [PointInfo(Device.F, "2413")]
        F413 = 2413,
        [PointInfo(Device.F, "2414")]
        F414 = 2414,
        [PointInfo(Device.F, "2415")]
        F415 = 2415,
        [PointInfo(Device.F, "2416")]
        F416 = 2416,
        [PointInfo(Device.F, "2417")]
        F417 = 2417,
        [PointInfo(Device.F, "2418")]
        F418 = 2418,
        [PointInfo(Device.F, "2419")]
        F419 = 2419,
        [PointInfo(Device.F, "2420")]
        F420 = 2420,
        [PointInfo(Device.F, "2421")]
        F421 = 2421,
        [PointInfo(Device.F, "2422")]
        F422 = 2422,
        [PointInfo(Device.F, "2423")]
        F423 = 2423,
        [PointInfo(Device.F, "2424")]
        F424 = 2424,
        [PointInfo(Device.F, "2425")]
        F425 = 2425,
        [PointInfo(Device.F, "2426")]
        F426 = 2426,
        [PointInfo(Device.F, "2427")]
        F427 = 2427,
        [PointInfo(Device.F, "2428")]
        F428 = 2428,
        [PointInfo(Device.F, "2429")]
        F429 = 2429,
        [PointInfo(Device.F, "2430")]
        F430 = 2430,
        [PointInfo(Device.F, "2431")]
        F431 = 2431,
        [PointInfo(Device.F, "2432")]
        F432 = 2432,
        [PointInfo(Device.F, "2433")]
        F433 = 2433,
        [PointInfo(Device.F, "2434")]
        F434 = 2434,
        [PointInfo(Device.F, "2435")]
        F435 = 2435,
        [PointInfo(Device.F, "2436")]
        F436 = 2436,
        [PointInfo(Device.F, "2437")]
        F437 = 2437,
        [PointInfo(Device.F, "2438")]
        F438 = 2438,
        [PointInfo(Device.F, "2439")]
        F439 = 2439,
        [PointInfo(Device.F, "2440")]
        F440 = 2440,
        [PointInfo(Device.F, "2441")]
        F441 = 2441,
        [PointInfo(Device.F, "2442")]
        F442 = 2442,
        [PointInfo(Device.F, "2443")]
        F443 = 2443,
        [PointInfo(Device.F, "2444")]
        F444 = 2444,
        [PointInfo(Device.F, "2445")]
        F445 = 2445,
        [PointInfo(Device.F, "2446")]
        F446 = 2446,
        [PointInfo(Device.F, "2447")]
        F447 = 2447,
        [PointInfo(Device.F, "2448")]
        F448 = 2448,
        [PointInfo(Device.F, "2449")]
        F449 = 2449,
        [PointInfo(Device.F, "2450")]
        F450 = 2450,
        [PointInfo(Device.F, "2451")]
        F451 = 2451,
        [PointInfo(Device.F, "2452")]
        F452 = 2452,
        [PointInfo(Device.F, "2453")]
        F453 = 2453,
        [PointInfo(Device.F, "2454")]
        F454 = 2454,
        [PointInfo(Device.F, "2455")]
        F455 = 2455,
        [PointInfo(Device.F, "2456")]
        F456 = 2456,
        [PointInfo(Device.F, "2457")]
        F457 = 2457,
        [PointInfo(Device.F, "2458")]
        F458 = 2458,
        [PointInfo(Device.F, "2459")]
        F459 = 2459,
        [PointInfo(Device.F, "2460")]
        F460 = 2460,
        [PointInfo(Device.F, "2461")]
        F461 = 2461,
        [PointInfo(Device.F, "2462")]
        F462 = 2462,
        [PointInfo(Device.F, "2463")]
        F463 = 2463,
        [PointInfo(Device.F, "2464")]
        F464 = 2464,
        [PointInfo(Device.F, "2465")]
        F465 = 2465,
        [PointInfo(Device.F, "2466")]
        F466 = 2466,
        [PointInfo(Device.F, "2467")]
        F467 = 2467,
        [PointInfo(Device.F, "2468")]
        F468 = 2468,
        [PointInfo(Device.F, "2469")]
        F469 = 2469,
        [PointInfo(Device.F, "2470")]
        F470 = 2470,
        [PointInfo(Device.F, "2471")]
        F471 = 2471,
        [PointInfo(Device.F, "2472")]
        F472 = 2472,
        [PointInfo(Device.F, "2473")]
        F473 = 2473,
        [PointInfo(Device.F, "2474")]
        F474 = 2474,
        [PointInfo(Device.F, "2475")]
        F475 = 2475,
        [PointInfo(Device.F, "2476")]
        F476 = 2476,
        [PointInfo(Device.F, "2477")]
        F477 = 2477,
        [PointInfo(Device.F, "2478")]
        F478 = 2478,
        [PointInfo(Device.F, "2479")]
        F479 = 2479,
        [PointInfo(Device.F, "2480")]
        F480 = 2480,
        [PointInfo(Device.F, "2481")]
        F481 = 2481,
        [PointInfo(Device.F, "2482")]
        F482 = 2482,
        [PointInfo(Device.F, "2483")]
        F483 = 2483,
        [PointInfo(Device.F, "2484")]
        F484 = 2484,
        [PointInfo(Device.F, "2485")]
        F485 = 2485,
        [PointInfo(Device.F, "2486")]
        F486 = 2486,
        [PointInfo(Device.F, "2487")]
        F487 = 2487,
        [PointInfo(Device.F, "2488")]
        F488 = 2488,
        [PointInfo(Device.F, "2489")]
        F489 = 2489,
        [PointInfo(Device.F, "2490")]
        F490 = 2490,
        [PointInfo(Device.F, "2491")]
        F491 = 2491,
        [PointInfo(Device.F, "2492")]
        F492 = 2492,
        [PointInfo(Device.F, "2493")]
        F493 = 2493,
        [PointInfo(Device.F, "2494")]
        F494 = 2494,
        [PointInfo(Device.F, "2495")]
        F495 = 2495,
        [PointInfo(Device.F, "2496")]
        F496 = 2496,
        [PointInfo(Device.F, "2497")]
        F497 = 2497,
        [PointInfo(Device.F, "2498")]
        F498 = 2498,
        [PointInfo(Device.F, "2499")]
        F499 = 2499,
        [PointInfo(Device.F, "2500")]
        F500 = 2500,
        [PointInfo(Device.F, "2501")]
        F501 = 2501,
        [PointInfo(Device.F, "2502")]
        F502 = 2502,
        [PointInfo(Device.F, "2503")]
        F503 = 2503,
        [PointInfo(Device.F, "2504")]
        F504 = 2504,
        [PointInfo(Device.F, "2505")]
        F505 = 2505,
        [PointInfo(Device.F, "2506")]
        F506 = 2506,
        [PointInfo(Device.F, "2507")]
        F507 = 2507,
        [PointInfo(Device.F, "2508")]
        F508 = 2508,
        [PointInfo(Device.F, "2509")]
        F509 = 2509,
        [PointInfo(Device.F, "2510")]
        F510 = 2510,
        [PointInfo(Device.F, "2511")]
        F511 = 2511,
        [PointInfo(Device.F, "2512")]
        F512 = 2512,
        [PointInfo(Device.F, "2513")]
        F513 = 2513,
        [PointInfo(Device.F, "2514")]
        F514 = 2514,
        [PointInfo(Device.F, "2515")]
        F515 = 2515,
        [PointInfo(Device.F, "2516")]
        F516 = 2516,
        [PointInfo(Device.F, "2517")]
        F517 = 2517,
        [PointInfo(Device.F, "2518")]
        F518 = 2518,
        [PointInfo(Device.F, "2519")]
        F519 = 2519,
        [PointInfo(Device.F, "2520")]
        F520 = 2520,
        [PointInfo(Device.F, "2521")]
        F521 = 2521,
        [PointInfo(Device.F, "2522")]
        F522 = 2522,
        [PointInfo(Device.F, "2523")]
        F523 = 2523,
        [PointInfo(Device.F, "2524")]
        F524 = 2524,
        [PointInfo(Device.F, "2525")]
        F525 = 2525,
        [PointInfo(Device.F, "2526")]
        F526 = 2526,
        [PointInfo(Device.F, "2527")]
        F527 = 2527,
        [PointInfo(Device.F, "2528")]
        F528 = 2528,
        [PointInfo(Device.F, "2529")]
        F529 = 2529,
        [PointInfo(Device.F, "2530")]
        F530 = 2530,
        [PointInfo(Device.F, "2531")]
        F531 = 2531,
        [PointInfo(Device.F, "2532")]
        F532 = 2532,
        [PointInfo(Device.F, "2533")]
        F533 = 2533,
        [PointInfo(Device.F, "2534")]
        F534 = 2534,
        [PointInfo(Device.F, "2535")]
        F535 = 2535,
        [PointInfo(Device.F, "2536")]
        F536 = 2536,
        [PointInfo(Device.F, "2537")]
        F537 = 2537,
        [PointInfo(Device.F, "2538")]
        F538 = 2538,
        [PointInfo(Device.F, "2539")]
        F539 = 2539,
        [PointInfo(Device.F, "2540")]
        F540 = 2540,
        [PointInfo(Device.F, "2541")]
        F541 = 2541,
        [PointInfo(Device.F, "2542")]
        F542 = 2542,
        [PointInfo(Device.F, "2543")]
        F543 = 2543,
        [PointInfo(Device.F, "2544")]
        F544 = 2544,
        [PointInfo(Device.F, "2545")]
        F545 = 2545,
        [PointInfo(Device.F, "2546")]
        F546 = 2546,
        [PointInfo(Device.F, "2547")]
        F547 = 2547,
        [PointInfo(Device.F, "2548")]
        F548 = 2548,
        [PointInfo(Device.F, "2549")]
        F549 = 2549,
        [PointInfo(Device.F, "2550")]
        F550 = 2550,
        [PointInfo(Device.F, "2551")]
        F551 = 2551,
        [PointInfo(Device.F, "2552")]
        F552 = 2552,
        [PointInfo(Device.F, "2553")]
        F553 = 2553,
        [PointInfo(Device.F, "2554")]
        F554 = 2554,
        [PointInfo(Device.F, "2555")]
        F555 = 2555,
        [PointInfo(Device.F, "2556")]
        F556 = 2556,
        [PointInfo(Device.F, "2557")]
        F557 = 2557,
        [PointInfo(Device.F, "2558")]
        F558 = 2558,
        [PointInfo(Device.F, "2559")]
        F559 = 2559,
        [PointInfo(Device.F, "2560")]
        F560 = 2560,
        [PointInfo(Device.F, "2561")]
        F561 = 2561,
        [PointInfo(Device.F, "2562")]
        F562 = 2562,
        [PointInfo(Device.F, "2563")]
        F563 = 2563,
        [PointInfo(Device.F, "2564")]
        F564 = 2564,
        [PointInfo(Device.F, "2565")]
        F565 = 2565,
        [PointInfo(Device.F, "2566")]
        F566 = 2566,
        [PointInfo(Device.F, "2567")]
        F567 = 2567,
        [PointInfo(Device.F, "2568")]
        F568 = 2568,
        [PointInfo(Device.F, "2569")]
        F569 = 2569,
        [PointInfo(Device.F, "2570")]
        F570 = 2570,
        [PointInfo(Device.F, "2571")]
        F571 = 2571,
        [PointInfo(Device.F, "2572")]
        F572 = 2572,
        [PointInfo(Device.F, "2573")]
        F573 = 2573,
        [PointInfo(Device.F, "2574")]
        F574 = 2574,
        [PointInfo(Device.F, "2575")]
        F575 = 2575,
        [PointInfo(Device.F, "2576")]
        F576 = 2576,
        [PointInfo(Device.F, "2577")]
        F577 = 2577,
        [PointInfo(Device.F, "2578")]
        F578 = 2578,
        [PointInfo(Device.F, "2579")]
        F579 = 2579,
        [PointInfo(Device.F, "2580")]
        F580 = 2580,
        [PointInfo(Device.F, "2581")]
        F581 = 2581,
        [PointInfo(Device.F, "2582")]
        F582 = 2582,
        [PointInfo(Device.F, "2583")]
        F583 = 2583,
        [PointInfo(Device.F, "2584")]
        F584 = 2584,
        [PointInfo(Device.F, "2585")]
        F585 = 2585,
        [PointInfo(Device.F, "2586")]
        F586 = 2586,
        [PointInfo(Device.F, "2587")]
        F587 = 2587,
        [PointInfo(Device.F, "2588")]
        F588 = 2588,
        [PointInfo(Device.F, "2589")]
        F589 = 2589,
        [PointInfo(Device.F, "2590")]
        F590 = 2590,
        [PointInfo(Device.F, "2591")]
        F591 = 2591,
        [PointInfo(Device.F, "2592")]
        F592 = 2592,
        [PointInfo(Device.F, "2593")]
        F593 = 2593,
        [PointInfo(Device.F, "2594")]
        F594 = 2594,
        [PointInfo(Device.F, "2595")]
        F595 = 2595,
        [PointInfo(Device.F, "2596")]
        F596 = 2596,
        [PointInfo(Device.F, "2597")]
        F597 = 2597,
        [PointInfo(Device.F, "2598")]
        F598 = 2598,
        [PointInfo(Device.F, "2599")]
        F599 = 2599,
        [PointInfo(Device.F, "2600")]
        F600 = 2600,
        [PointInfo(Device.F, "2601")]
        F601 = 2601,
        [PointInfo(Device.F, "2602")]
        F602 = 2602,
        [PointInfo(Device.F, "2603")]
        F603 = 2603,
        [PointInfo(Device.F, "2604")]
        F604 = 2604,
        [PointInfo(Device.F, "2605")]
        F605 = 2605,
        [PointInfo(Device.F, "2606")]
        F606 = 2606,
        [PointInfo(Device.F, "2607")]
        F607 = 2607,
        [PointInfo(Device.F, "2608")]
        F608 = 2608,
        [PointInfo(Device.F, "2609")]
        F609 = 2609,
        [PointInfo(Device.F, "2610")]
        F610 = 2610,
        [PointInfo(Device.F, "2611")]
        F611 = 2611,
        [PointInfo(Device.F, "2612")]
        F612 = 2612,
        [PointInfo(Device.F, "2613")]
        F613 = 2613,
        [PointInfo(Device.F, "2614")]
        F614 = 2614,
        [PointInfo(Device.F, "2615")]
        F615 = 2615,
        [PointInfo(Device.F, "2616")]
        F616 = 2616,
        [PointInfo(Device.F, "2617")]
        F617 = 2617,
        [PointInfo(Device.F, "2618")]
        F618 = 2618,
        [PointInfo(Device.F, "2619")]
        F619 = 2619,
        [PointInfo(Device.F, "2620")]
        F620 = 2620,
        [PointInfo(Device.F, "2621")]
        F621 = 2621,
        [PointInfo(Device.F, "2622")]
        F622 = 2622,
        [PointInfo(Device.F, "2623")]
        F623 = 2623,
        [PointInfo(Device.F, "2624")]
        F624 = 2624,
        [PointInfo(Device.F, "2625")]
        F625 = 2625,
        [PointInfo(Device.F, "2626")]
        F626 = 2626,
        [PointInfo(Device.F, "2627")]
        F627 = 2627,
        [PointInfo(Device.F, "2628")]
        F628 = 2628,
        [PointInfo(Device.F, "2629")]
        F629 = 2629,
        [PointInfo(Device.F, "2630")]
        F630 = 2630,
        [PointInfo(Device.F, "2631")]
        F631 = 2631,
        [PointInfo(Device.F, "2632")]
        F632 = 2632,
        [PointInfo(Device.F, "2633")]
        F633 = 2633,
        [PointInfo(Device.F, "2634")]
        F634 = 2634,
        [PointInfo(Device.F, "2635")]
        F635 = 2635,
        [PointInfo(Device.F, "2636")]
        F636 = 2636,
        [PointInfo(Device.F, "2637")]
        F637 = 2637,
        [PointInfo(Device.F, "2638")]
        F638 = 2638,
        [PointInfo(Device.F, "2639")]
        F639 = 2639,
        [PointInfo(Device.F, "2640")]
        F640 = 2640,
        [PointInfo(Device.F, "2641")]
        F641 = 2641,
        [PointInfo(Device.F, "2642")]
        F642 = 2642,
        [PointInfo(Device.F, "2643")]
        F643 = 2643,
        [PointInfo(Device.F, "2644")]
        F644 = 2644,
        [PointInfo(Device.F, "2645")]
        F645 = 2645,
        [PointInfo(Device.F, "2646")]
        F646 = 2646,
        [PointInfo(Device.F, "2647")]
        F647 = 2647,
        [PointInfo(Device.F, "2648")]
        F648 = 2648,
        [PointInfo(Device.F, "2649")]
        F649 = 2649,
        [PointInfo(Device.F, "2650")]
        F650 = 2650,
        [PointInfo(Device.F, "2651")]
        F651 = 2651,
        [PointInfo(Device.F, "2652")]
        F652 = 2652,
        [PointInfo(Device.F, "2653")]
        F653 = 2653,
        [PointInfo(Device.F, "2654")]
        F654 = 2654,
        [PointInfo(Device.F, "2655")]
        F655 = 2655,
        [PointInfo(Device.F, "2656")]
        F656 = 2656,
        [PointInfo(Device.F, "2657")]
        F657 = 2657,
        [PointInfo(Device.F, "2658")]
        F658 = 2658,
        [PointInfo(Device.F, "2659")]
        F659 = 2659,
        [PointInfo(Device.F, "2660")]
        F660 = 2660,
        [PointInfo(Device.F, "2661")]
        F661 = 2661,
        [PointInfo(Device.F, "2662")]
        F662 = 2662,
        [PointInfo(Device.F, "2663")]
        F663 = 2663,
        [PointInfo(Device.F, "2664")]
        F664 = 2664,
        [PointInfo(Device.F, "2665")]
        F665 = 2665,
        [PointInfo(Device.F, "2666")]
        F666 = 2666,
        [PointInfo(Device.F, "2667")]
        F667 = 2667,
        [PointInfo(Device.F, "2668")]
        F668 = 2668,
        [PointInfo(Device.F, "2669")]
        F669 = 2669,
        [PointInfo(Device.F, "2670")]
        F670 = 2670,
        [PointInfo(Device.F, "2671")]
        F671 = 2671,
        [PointInfo(Device.F, "2672")]
        F672 = 2672,
        [PointInfo(Device.F, "2673")]
        F673 = 2673,
        [PointInfo(Device.F, "2674")]
        F674 = 2674,
        [PointInfo(Device.F, "2675")]
        F675 = 2675,
        [PointInfo(Device.F, "2676")]
        F676 = 2676,
        [PointInfo(Device.F, "2677")]
        F677 = 2677,
        [PointInfo(Device.F, "2678")]
        F678 = 2678,
        [PointInfo(Device.F, "2679")]
        F679 = 2679,
        [PointInfo(Device.F, "2680")]
        F680 = 2680,
        [PointInfo(Device.F, "2681")]
        F681 = 2681,
        [PointInfo(Device.F, "2682")]
        F682 = 2682,
        [PointInfo(Device.F, "2683")]
        F683 = 2683,
        [PointInfo(Device.F, "2684")]
        F684 = 2684,
        [PointInfo(Device.F, "2685")]
        F685 = 2685,
        [PointInfo(Device.F, "2686")]
        F686 = 2686,
        [PointInfo(Device.F, "2687")]
        F687 = 2687,
        [PointInfo(Device.F, "2688")]
        F688 = 2688,
        [PointInfo(Device.F, "2689")]
        F689 = 2689,
        [PointInfo(Device.F, "2690")]
        F690 = 2690,
        [PointInfo(Device.F, "2691")]
        F691 = 2691,
        [PointInfo(Device.F, "2692")]
        F692 = 2692,
        [PointInfo(Device.F, "2693")]
        F693 = 2693,
        [PointInfo(Device.F, "2694")]
        F694 = 2694,
        [PointInfo(Device.F, "2695")]
        F695 = 2695,
        [PointInfo(Device.F, "2696")]
        F696 = 2696,
        [PointInfo(Device.F, "2697")]
        F697 = 2697,
        [PointInfo(Device.F, "2698")]
        F698 = 2698,
        [PointInfo(Device.F, "2699")]
        F699 = 2699,
        [PointInfo(Device.F, "2700")]
        F700 = 2700,
        [PointInfo(Device.F, "2701")]
        F701 = 2701,
        [PointInfo(Device.F, "2702")]
        F702 = 2702,
        [PointInfo(Device.F, "2703")]
        F703 = 2703,
        [PointInfo(Device.F, "2704")]
        F704 = 2704,
        [PointInfo(Device.F, "2705")]
        F705 = 2705,
        [PointInfo(Device.F, "2706")]
        F706 = 2706,
        [PointInfo(Device.F, "2707")]
        F707 = 2707,
        [PointInfo(Device.F, "2708")]
        F708 = 2708,
        [PointInfo(Device.F, "2709")]
        F709 = 2709,
        [PointInfo(Device.F, "2710")]
        F710 = 2710,
        [PointInfo(Device.F, "2711")]
        F711 = 2711,
        [PointInfo(Device.F, "2712")]
        F712 = 2712,
        [PointInfo(Device.F, "2713")]
        F713 = 2713,
        [PointInfo(Device.F, "2714")]
        F714 = 2714,
        [PointInfo(Device.F, "2715")]
        F715 = 2715,
        [PointInfo(Device.F, "2716")]
        F716 = 2716,
        [PointInfo(Device.F, "2717")]
        F717 = 2717,
        [PointInfo(Device.F, "2718")]
        F718 = 2718,
        [PointInfo(Device.F, "2719")]
        F719 = 2719,
        [PointInfo(Device.F, "2720")]
        F720 = 2720,
        [PointInfo(Device.F, "2721")]
        F721 = 2721,
        [PointInfo(Device.F, "2722")]
        F722 = 2722,
        [PointInfo(Device.F, "2723")]
        F723 = 2723,
        [PointInfo(Device.F, "2724")]
        F724 = 2724,
        [PointInfo(Device.F, "2725")]
        F725 = 2725,
        [PointInfo(Device.F, "2726")]
        F726 = 2726,
        [PointInfo(Device.F, "2727")]
        F727 = 2727,
        [PointInfo(Device.F, "2728")]
        F728 = 2728,
        [PointInfo(Device.F, "2729")]
        F729 = 2729,
        [PointInfo(Device.F, "2730")]
        F730 = 2730,
        [PointInfo(Device.F, "2731")]
        F731 = 2731,
        [PointInfo(Device.F, "2732")]
        F732 = 2732,
        [PointInfo(Device.F, "2733")]
        F733 = 2733,
        [PointInfo(Device.F, "2734")]
        F734 = 2734,
        [PointInfo(Device.F, "2735")]
        F735 = 2735,
        [PointInfo(Device.F, "2736")]
        F736 = 2736,
        [PointInfo(Device.F, "2737")]
        F737 = 2737,
        [PointInfo(Device.F, "2738")]
        F738 = 2738,
        [PointInfo(Device.F, "2739")]
        F739 = 2739,
        [PointInfo(Device.F, "2740")]
        F740 = 2740,
        [PointInfo(Device.F, "2741")]
        F741 = 2741,
        [PointInfo(Device.F, "2742")]
        F742 = 2742,
        [PointInfo(Device.F, "2743")]
        F743 = 2743,
        [PointInfo(Device.F, "2744")]
        F744 = 2744,
        [PointInfo(Device.F, "2745")]
        F745 = 2745,
        [PointInfo(Device.F, "2746")]
        F746 = 2746,
        [PointInfo(Device.F, "2747")]
        F747 = 2747,
        [PointInfo(Device.F, "2748")]
        F748 = 2748,
        [PointInfo(Device.F, "2749")]
        F749 = 2749,
        [PointInfo(Device.F, "2750")]
        F750 = 2750,
        [PointInfo(Device.F, "2751")]
        F751 = 2751,
        [PointInfo(Device.F, "2752")]
        F752 = 2752,
        [PointInfo(Device.F, "2753")]
        F753 = 2753,
        [PointInfo(Device.F, "2754")]
        F754 = 2754,
        [PointInfo(Device.F, "2755")]
        F755 = 2755,
        [PointInfo(Device.F, "2756")]
        F756 = 2756,
        [PointInfo(Device.F, "2757")]
        F757 = 2757,
        [PointInfo(Device.F, "2758")]
        F758 = 2758,
        [PointInfo(Device.F, "2759")]
        F759 = 2759,
        [PointInfo(Device.F, "2760")]
        F760 = 2760,
        [PointInfo(Device.F, "2761")]
        F761 = 2761,
        [PointInfo(Device.F, "2762")]
        F762 = 2762,
        [PointInfo(Device.F, "2763")]
        F763 = 2763,
        [PointInfo(Device.F, "2764")]
        F764 = 2764,
        [PointInfo(Device.F, "2765")]
        F765 = 2765,
        [PointInfo(Device.F, "2766")]
        F766 = 2766,
        [PointInfo(Device.F, "2767")]
        F767 = 2767,
        [PointInfo(Device.F, "2768")]
        F768 = 2768,
        [PointInfo(Device.F, "2769")]
        F769 = 2769,
        [PointInfo(Device.F, "2770")]
        F770 = 2770,
        [PointInfo(Device.F, "2771")]
        F771 = 2771,
        [PointInfo(Device.F, "2772")]
        F772 = 2772,
        [PointInfo(Device.F, "2773")]
        F773 = 2773,
        [PointInfo(Device.F, "2774")]
        F774 = 2774,
        [PointInfo(Device.F, "2775")]
        F775 = 2775,
        [PointInfo(Device.F, "2776")]
        F776 = 2776,
        [PointInfo(Device.F, "2777")]
        F777 = 2777,
        [PointInfo(Device.F, "2778")]
        F778 = 2778,
        [PointInfo(Device.F, "2779")]
        F779 = 2779,
        [PointInfo(Device.F, "2780")]
        F780 = 2780,
        [PointInfo(Device.F, "2781")]
        F781 = 2781,
        [PointInfo(Device.F, "2782")]
        F782 = 2782,
        [PointInfo(Device.F, "2783")]
        F783 = 2783,
        [PointInfo(Device.F, "2784")]
        F784 = 2784,
        [PointInfo(Device.F, "2785")]
        F785 = 2785,
        [PointInfo(Device.F, "2786")]
        F786 = 2786,
        [PointInfo(Device.F, "2787")]
        F787 = 2787,
        [PointInfo(Device.F, "2788")]
        F788 = 2788,
        [PointInfo(Device.F, "2789")]
        F789 = 2789,
        [PointInfo(Device.F, "2790")]
        F790 = 2790,
        [PointInfo(Device.F, "2791")]
        F791 = 2791,
        [PointInfo(Device.F, "2792")]
        F792 = 2792,
        [PointInfo(Device.F, "2793")]
        F793 = 2793,
        [PointInfo(Device.F, "2794")]
        F794 = 2794,
        [PointInfo(Device.F, "2795")]
        F795 = 2795,
        [PointInfo(Device.F, "2796")]
        F796 = 2796,
        [PointInfo(Device.F, "2797")]
        F797 = 2797,
        [PointInfo(Device.F, "2798")]
        F798 = 2798,
        [PointInfo(Device.F, "2799")]
        F799 = 2799,
        //[PointInfo(Device.F, "2800")]
        //F800 = 2800,
        //[PointInfo(Device.F, "2801")]
        //F801 = 2801,
        //[PointInfo(Device.F, "2802")]
        //F802 = 2802,
        //[PointInfo(Device.F, "2803")]
        //F803 = 2803,
        //[PointInfo(Device.F, "2804")]
        //F804 = 2804,
        //[PointInfo(Device.F, "2805")]
        //F805 = 2805,
        //[PointInfo(Device.F, "2806")]
        //F806 = 2806,
        //[PointInfo(Device.F, "2807")]
        //F807 = 2807,
        //[PointInfo(Device.F, "2808")]
        //F808 = 2808,
        //[PointInfo(Device.F, "2809")]
        //F809 = 2809,
        //[PointInfo(Device.F, "2810")]
        //F810 = 2810,
        //[PointInfo(Device.F, "2811")]
        //F811 = 2811,
        //[PointInfo(Device.F, "2812")]
        //F812 = 2812,
        //[PointInfo(Device.F, "2813")]
        //F813 = 2813,
        //[PointInfo(Device.F, "2814")]
        //F814 = 2814,
        //[PointInfo(Device.F, "2815")]
        //F815 = 2815,
        //[PointInfo(Device.F, "2816")]
        //F816 = 2816,
        //[PointInfo(Device.F, "2817")]
        //F817 = 2817,
        //[PointInfo(Device.F, "2818")]
        //F818 = 2818,
        //[PointInfo(Device.F, "2819")]
        //F819 = 2819,
        //[PointInfo(Device.F, "2820")]
        //F820 = 2820,
        //[PointInfo(Device.F, "2821")]
        //F821 = 2821,
        //[PointInfo(Device.F, "2822")]
        //F822 = 2822,
        //[PointInfo(Device.F, "2823")]
        //F823 = 2823,
        //[PointInfo(Device.F, "2824")]
        //F824 = 2824,
        //[PointInfo(Device.F, "2825")]
        //F825 = 2825,
        //[PointInfo(Device.F, "2826")]
        //F826 = 2826,
        //[PointInfo(Device.F, "2827")]
        //F827 = 2827,
        //[PointInfo(Device.F, "2828")]
        //F828 = 2828,
        //[PointInfo(Device.F, "2829")]
        //F829 = 2829,
        //[PointInfo(Device.F, "2830")]
        //F830 = 2830,
        //[PointInfo(Device.F, "2831")]
        //F831 = 2831,
        //[PointInfo(Device.F, "2832")]
        //F832 = 2832,
        //[PointInfo(Device.F, "2833")]
        //F833 = 2833,
        //[PointInfo(Device.F, "2834")]
        //F834 = 2834,
        //[PointInfo(Device.F, "2835")]
        //F835 = 2835,
        //[PointInfo(Device.F, "2836")]
        //F836 = 2836,
        //[PointInfo(Device.F, "2837")]
        //F837 = 2837,
        //[PointInfo(Device.F, "2838")]
        //F838 = 2838,
        //[PointInfo(Device.F, "2839")]
        //F839 = 2839,
        //[PointInfo(Device.F, "2840")]
        //F840 = 2840,
        //[PointInfo(Device.F, "2841")]
        //F841 = 2841,
        //[PointInfo(Device.F, "2842")]
        //F842 = 2842,
        //[PointInfo(Device.F, "2843")]
        //F843 = 2843,
        //[PointInfo(Device.F, "2844")]
        //F844 = 2844,
        //[PointInfo(Device.F, "2845")]
        //F845 = 2845,
        //[PointInfo(Device.F, "2846")]
        //F846 = 2846,
        //[PointInfo(Device.F, "2847")]
        //F847 = 2847,
        //[PointInfo(Device.F, "2848")]
        //F848 = 2848,
        //[PointInfo(Device.F, "2849")]
        //F849 = 2849,
        //[PointInfo(Device.F, "2850")]
        //F850 = 2850,
        //[PointInfo(Device.F, "2851")]
        //F851 = 2851,
        //[PointInfo(Device.F, "2852")]
        //F852 = 2852,
        //[PointInfo(Device.F, "2853")]
        //F853 = 2853,
        //[PointInfo(Device.F, "2854")]
        //F854 = 2854,
        //[PointInfo(Device.F, "2855")]
        //F855 = 2855,
        //[PointInfo(Device.F, "2856")]
        //F856 = 2856,
        //[PointInfo(Device.F, "2857")]
        //F857 = 2857,
        //[PointInfo(Device.F, "2858")]
        //F858 = 2858,
        //[PointInfo(Device.F, "2859")]
        //F859 = 2859,
        //[PointInfo(Device.F, "2860")]
        //F860 = 2860,
        //[PointInfo(Device.F, "2861")]
        //F861 = 2861,
        //[PointInfo(Device.F, "2862")]
        //F862 = 2862,
        //[PointInfo(Device.F, "2863")]
        //F863 = 2863,
        //[PointInfo(Device.F, "2864")]
        //F864 = 2864,
        //[PointInfo(Device.F, "2865")]
        //F865 = 2865,
        //[PointInfo(Device.F, "2866")]
        //F866 = 2866,
        //[PointInfo(Device.F, "2867")]
        //F867 = 2867,
        //[PointInfo(Device.F, "2868")]
        //F868 = 2868,
        //[PointInfo(Device.F, "2869")]
        //F869 = 2869,
        //[PointInfo(Device.F, "2870")]
        //F870 = 2870,
        //[PointInfo(Device.F, "2871")]
        //F871 = 2871,
        //[PointInfo(Device.F, "2872")]
        //F872 = 2872,
        //[PointInfo(Device.F, "2873")]
        //F873 = 2873,
        //[PointInfo(Device.F, "2874")]
        //F874 = 2874,
        //[PointInfo(Device.F, "2875")]
        //F875 = 2875,
        //[PointInfo(Device.F, "2876")]
        //F876 = 2876,
        //[PointInfo(Device.F, "2877")]
        //F877 = 2877,
        //[PointInfo(Device.F, "2878")]
        //F878 = 2878,
        //[PointInfo(Device.F, "2879")]
        //F879 = 2879,
        //[PointInfo(Device.F, "2880")]
        //F880 = 2880,
        //[PointInfo(Device.F, "2881")]
        //F881 = 2881,
        //[PointInfo(Device.F, "2882")]
        //F882 = 2882,
        //[PointInfo(Device.F, "2883")]
        //F883 = 2883,
        //[PointInfo(Device.F, "2884")]
        //F884 = 2884,
        //[PointInfo(Device.F, "2885")]
        //F885 = 2885,
        //[PointInfo(Device.F, "2886")]
        //F886 = 2886,
        //[PointInfo(Device.F, "2887")]
        //F887 = 2887,
        //[PointInfo(Device.F, "2888")]
        //F888 = 2888,
        //[PointInfo(Device.F, "2889")]
        //F889 = 2889,
        //[PointInfo(Device.F, "2890")]
        //F890 = 2890,
        //[PointInfo(Device.F, "2891")]
        //F891 = 2891,
        //[PointInfo(Device.F, "2892")]
        //F892 = 2892,
        //[PointInfo(Device.F, "2893")]
        //F893 = 2893,
        //[PointInfo(Device.F, "2894")]
        //F894 = 2894,
        //[PointInfo(Device.F, "2895")]
        //F895 = 2895,
        //[PointInfo(Device.F, "2896")]
        //F896 = 2896,
        //[PointInfo(Device.F, "2897")]
        //F897 = 2897,
        //[PointInfo(Device.F, "2898")]
        //F898 = 2898,
        //[PointInfo(Device.F, "2899")]
        //F899 = 2899,
        [PointInfo(Device.D, "軸1軸錯誤編號")]
        D3104 = 23104,
        [PointInfo(Device.D, "軸1軸警報編號")]
        D3105 = 23105,
        [PointInfo(Device.D, "軸2軸錯誤編號")]
        D3204 = 23204,
        [PointInfo(Device.D, "軸2軸警報編號")]
        D3205 = 23205,
        [PointInfo(Device.D, "軸3軸錯誤編號")]
        D3304 = 23304,
        [PointInfo(Device.D, "軸3軸警報編號")]
        D3305 = 23305,
        [PointInfo(Device.D, "軸4軸錯誤編號")]
        D3404 = 23404,
        [PointInfo(Device.D, "軸4軸警報編號")]
        D3405 = 23405,
        [PointInfo(Device.D, "軸5軸錯誤編號")]
        D3504 = 23504,
        [PointInfo(Device.D, "軸5軸警報編號")]
        D3505 = 23505,
        [PointInfo(Device.D, "軸6軸錯誤編號")]
        D3604 = 23604,
        [PointInfo(Device.D, "軸6軸警報編號")]
        D3605 = 23605,
    }
}
