using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 警報點</summary>
    public enum AlarmPoint
    {
        [PointInfo(Device.F, "3000")]
        F000 = 3000,
        [PointInfo(Device.F, "3001")]
        F001 = 3001,
        [PointInfo(Device.F, "3002")]
        F002 = 3002,
        [PointInfo(Device.F, "3003")]
        F003 = 3003,
        [PointInfo(Device.F, "3004")]
        F004 = 3004,
        [PointInfo(Device.F, "3005")]
        F005 = 3005,
        [PointInfo(Device.F, "3006")]
        F006 = 3006,
        [PointInfo(Device.F, "3007")]
        F007 = 3007,
        [PointInfo(Device.F, "3008")]
        F008 = 3008,
        [PointInfo(Device.F, "3009")]
        F009 = 3009,
        [PointInfo(Device.F, "3010")]
        F010 = 3010,
        [PointInfo(Device.F, "3011")]
        F011 = 3011,
        [PointInfo(Device.F, "3012")]
        F012 = 3012,
        [PointInfo(Device.F, "3013")]
        F013 = 3013,
        [PointInfo(Device.F, "3014")]
        F014 = 3014,
        [PointInfo(Device.F, "3015")]
        F015 = 3015,
        [PointInfo(Device.F, "3016")]
        F016 = 3016,
        [PointInfo(Device.F, "3017")]
        F017 = 3017,
        [PointInfo(Device.F, "3018")]
        F018 = 3018,
        [PointInfo(Device.F, "3019")]
        F019 = 3019,
        [PointInfo(Device.F, "3020")]
        F020 = 3020,
        [PointInfo(Device.F, "3021")]
        F021 = 3021,
        [PointInfo(Device.F, "3022")]
        F022 = 3022,
        [PointInfo(Device.F, "3023")]
        F023 = 3023,
        [PointInfo(Device.F, "3024")]
        F024 = 3024,
        [PointInfo(Device.F, "3025")]
        F025 = 3025,
        [PointInfo(Device.F, "3026")]
        F026 = 3026,
        [PointInfo(Device.F, "3027")]
        F027 = 3027,
        [PointInfo(Device.F, "3028")]
        F028 = 3028,
        [PointInfo(Device.F, "3029")]
        F029 = 3029,
        [PointInfo(Device.F, "3030")]
        F030 = 3030,
        [PointInfo(Device.F, "3031")]
        F031 = 3031,
        [PointInfo(Device.F, "3032")]
        F032 = 3032,
        [PointInfo(Device.F, "3033")]
        F033 = 3033,
        [PointInfo(Device.F, "3034")]
        F034 = 3034,
        [PointInfo(Device.F, "3035")]
        F035 = 3035,
        [PointInfo(Device.F, "3036")]
        F036 = 3036,
        [PointInfo(Device.F, "3037")]
        F037 = 3037,
        [PointInfo(Device.F, "3038")]
        F038 = 3038,
        [PointInfo(Device.F, "3039")]
        F039 = 3039,
        [PointInfo(Device.F, "3040")]
        F040 = 3040,
        [PointInfo(Device.F, "3041")]
        F041 = 3041,
        [PointInfo(Device.F, "3042")]
        F042 = 3042,
        [PointInfo(Device.F, "3043")]
        F043 = 3043,
        [PointInfo(Device.F, "3044")]
        F044 = 3044,
        [PointInfo(Device.F, "3045")]
        F045 = 3045,
        [PointInfo(Device.F, "3046")]
        F046 = 3046,
        [PointInfo(Device.F, "3047")]
        F047 = 3047,
        [PointInfo(Device.F, "3048")]
        F048 = 3048,
        [PointInfo(Device.F, "3049")]
        F049 = 3049,
        [PointInfo(Device.F, "3050")]
        F050 = 3050,
        [PointInfo(Device.F, "3051")]
        F051 = 3051,
        [PointInfo(Device.F, "3052")]
        F052 = 3052,
        [PointInfo(Device.F, "3053")]
        F053 = 3053,
        [PointInfo(Device.F, "3054")]
        F054 = 3054,
        [PointInfo(Device.F, "3055")]
        F055 = 3055,
        [PointInfo(Device.F, "3056")]
        F056 = 3056,
        [PointInfo(Device.F, "3057")]
        F057 = 3057,
        [PointInfo(Device.F, "3058")]
        F058 = 3058,
        [PointInfo(Device.F, "3059")]
        F059 = 3059,
        [PointInfo(Device.F, "3060")]
        F060 = 3060,
        [PointInfo(Device.F, "3061")]
        F061 = 3061,
        [PointInfo(Device.F, "3062")]
        F062 = 3062,
        [PointInfo(Device.F, "3063")]
        F063 = 3063,
        [PointInfo(Device.F, "3064")]
        F064 = 3064,
        [PointInfo(Device.F, "3065")]
        F065 = 3065,
        [PointInfo(Device.F, "3066")]
        F066 = 3066,
        [PointInfo(Device.F, "3067")]
        F067 = 3067,
        [PointInfo(Device.F, "3068")]
        F068 = 3068,
        [PointInfo(Device.F, "3069")]
        F069 = 3069,
        [PointInfo(Device.F, "3070")]
        F070 = 3070,
        [PointInfo(Device.F, "3071")]
        F071 = 3071,
        [PointInfo(Device.F, "3072")]
        F072 = 3072,
        [PointInfo(Device.F, "3073")]
        F073 = 3073,
        [PointInfo(Device.F, "3074")]
        F074 = 3074,
        [PointInfo(Device.F, "3075")]
        F075 = 3075,
        [PointInfo(Device.F, "3076")]
        F076 = 3076,
        [PointInfo(Device.F, "3077")]
        F077 = 3077,
        [PointInfo(Device.F, "3078")]
        F078 = 3078,
        [PointInfo(Device.F, "3079")]
        F079 = 3079,
        [PointInfo(Device.F, "3080")]
        F080 = 3080,
        [PointInfo(Device.F, "3081")]
        F081 = 3081,
        [PointInfo(Device.F, "3082")]
        F082 = 3082,
        [PointInfo(Device.F, "3083")]
        F083 = 3083,
        [PointInfo(Device.F, "3084")]
        F084 = 3084,
        [PointInfo(Device.F, "3085")]
        F085 = 3085,
        [PointInfo(Device.F, "3086")]
        F086 = 3086,
        [PointInfo(Device.F, "3087")]
        F087 = 3087,
        [PointInfo(Device.F, "3088")]
        F088 = 3088,
        [PointInfo(Device.F, "3089")]
        F089 = 3089,
        [PointInfo(Device.F, "3090")]
        F090 = 3090,
        [PointInfo(Device.F, "3091")]
        F091 = 3091,
        [PointInfo(Device.F, "3092")]
        F092 = 3092,
        [PointInfo(Device.F, "3093")]
        F093 = 3093,
        [PointInfo(Device.F, "3094")]
        F094 = 3094,
        [PointInfo(Device.F, "3095")]
        F095 = 3095,
        [PointInfo(Device.F, "3096")]
        F096 = 3096,
        [PointInfo(Device.F, "3097")]
        F097 = 3097,
        [PointInfo(Device.F, "3098")]
        F098 = 3098,
        [PointInfo(Device.F, "3099")]
        F099 = 3099,
        [PointInfo(Device.F, "3100")]
        F100 = 3100,
        [PointInfo(Device.F, "3101")]
        F101 = 3101,
        [PointInfo(Device.F, "3102")]
        F102 = 3102,
        [PointInfo(Device.F, "3103")]
        F103 = 3103,
        [PointInfo(Device.F, "3104")]
        F104 = 3104,
        [PointInfo(Device.F, "3105")]
        F105 = 3105,
        [PointInfo(Device.F, "3106")]
        F106 = 3106,
        [PointInfo(Device.F, "3107")]
        F107 = 3107,
        [PointInfo(Device.F, "3108")]
        F108 = 3108,
        [PointInfo(Device.F, "3109")]
        F109 = 3109,
        [PointInfo(Device.F, "3110")]
        F110 = 3110,
        [PointInfo(Device.F, "3111")]
        F111 = 3111,
        [PointInfo(Device.F, "3112")]
        F112 = 3112,
        [PointInfo(Device.F, "3113")]
        F113 = 3113,
        [PointInfo(Device.F, "3114")]
        F114 = 3114,
        [PointInfo(Device.F, "3115")]
        F115 = 3115,
        [PointInfo(Device.F, "3116")]
        F116 = 3116,
        [PointInfo(Device.F, "3117")]
        F117 = 3117,
        [PointInfo(Device.F, "3118")]
        F118 = 3118,
        [PointInfo(Device.F, "3119")]
        F119 = 3119,
        [PointInfo(Device.F, "3120")]
        F120 = 3120,
        [PointInfo(Device.F, "3121")]
        F121 = 3121,
        [PointInfo(Device.F, "3122")]
        F122 = 3122,
        [PointInfo(Device.F, "3123")]
        F123 = 3123,
        [PointInfo(Device.F, "3124")]
        F124 = 3124,
        [PointInfo(Device.F, "3125")]
        F125 = 3125,
        [PointInfo(Device.F, "3126")]
        F126 = 3126,
        [PointInfo(Device.F, "3127")]
        F127 = 3127,
        [PointInfo(Device.F, "3128")]
        F128 = 3128,
        [PointInfo(Device.F, "3129")]
        F129 = 3129,
        [PointInfo(Device.F, "3130")]
        F130 = 3130,
        [PointInfo(Device.F, "3131")]
        F131 = 3131,
        [PointInfo(Device.F, "3132")]
        F132 = 3132,
        [PointInfo(Device.F, "3133")]
        F133 = 3133,
        [PointInfo(Device.F, "3134")]
        F134 = 3134,
        [PointInfo(Device.F, "3135")]
        F135 = 3135,
        [PointInfo(Device.F, "3136")]
        F136 = 3136,
        [PointInfo(Device.F, "3137")]
        F137 = 3137,
        [PointInfo(Device.F, "3138")]
        F138 = 3138,
        [PointInfo(Device.F, "3139")]
        F139 = 3139,
        [PointInfo(Device.F, "3140")]
        F140 = 3140,
        [PointInfo(Device.F, "3141")]
        F141 = 3141,
        [PointInfo(Device.F, "3142")]
        F142 = 3142,
        [PointInfo(Device.F, "3143")]
        F143 = 3143,
        [PointInfo(Device.F, "3144")]
        F144 = 3144,
        [PointInfo(Device.F, "3145")]
        F145 = 3145,
        [PointInfo(Device.F, "3146")]
        F146 = 3146,
        [PointInfo(Device.F, "3147")]
        F147 = 3147,
        [PointInfo(Device.F, "3148")]
        F148 = 3148,
        [PointInfo(Device.F, "3149")]
        F149 = 3149,
        [PointInfo(Device.F, "3150")]
        F150 = 3150,
        [PointInfo(Device.F, "3151")]
        F151 = 3151,
        [PointInfo(Device.F, "3152")]
        F152 = 3152,
        [PointInfo(Device.F, "3153")]
        F153 = 3153,
        [PointInfo(Device.F, "3154")]
        F154 = 3154,
        [PointInfo(Device.F, "3155")]
        F155 = 3155,
        [PointInfo(Device.F, "3156")]
        F156 = 3156,
        [PointInfo(Device.F, "3157")]
        F157 = 3157,
        [PointInfo(Device.F, "3158")]
        F158 = 3158,
        [PointInfo(Device.F, "3159")]
        F159 = 3159,
        [PointInfo(Device.F, "3160")]
        F160 = 3160,
        [PointInfo(Device.F, "3161")]
        F161 = 3161,
        [PointInfo(Device.F, "3162")]
        F162 = 3162,
        [PointInfo(Device.F, "3163")]
        F163 = 3163,
        [PointInfo(Device.F, "3164")]
        F164 = 3164,
        [PointInfo(Device.F, "3165")]
        F165 = 3165,
        [PointInfo(Device.F, "3166")]
        F166 = 3166,
        [PointInfo(Device.F, "3167")]
        F167 = 3167,
        [PointInfo(Device.F, "3168")]
        F168 = 3168,
        [PointInfo(Device.F, "3169")]
        F169 = 3169,
        [PointInfo(Device.F, "3170")]
        F170 = 3170,
        [PointInfo(Device.F, "3171")]
        F171 = 3171,
        [PointInfo(Device.F, "3172")]
        F172 = 3172,
        [PointInfo(Device.F, "3173")]
        F173 = 3173,
        [PointInfo(Device.F, "3174")]
        F174 = 3174,
        [PointInfo(Device.F, "3175")]
        F175 = 3175,
        [PointInfo(Device.F, "3176")]
        F176 = 3176,
        [PointInfo(Device.F, "3177")]
        F177 = 3177,
        [PointInfo(Device.F, "3178")]
        F178 = 3178,
        [PointInfo(Device.F, "3179")]
        F179 = 3179,
        [PointInfo(Device.F, "3180")]
        F180 = 3180,
        [PointInfo(Device.F, "3181")]
        F181 = 3181,
        [PointInfo(Device.F, "3182")]
        F182 = 3182,
        [PointInfo(Device.F, "3183")]
        F183 = 3183,
        [PointInfo(Device.F, "3184")]
        F184 = 3184,
        [PointInfo(Device.F, "3185")]
        F185 = 3185,
        [PointInfo(Device.F, "3186")]
        F186 = 3186,
        [PointInfo(Device.F, "3187")]
        F187 = 3187,
        [PointInfo(Device.F, "3188")]
        F188 = 3188,
        [PointInfo(Device.F, "3189")]
        F189 = 3189,
        [PointInfo(Device.F, "3190")]
        F190 = 3190,
        [PointInfo(Device.F, "3191")]
        F191 = 3191,
        [PointInfo(Device.F, "3192")]
        F192 = 3192,
        [PointInfo(Device.F, "3193")]
        F193 = 3193,
        [PointInfo(Device.F, "3194")]
        F194 = 3194,
        [PointInfo(Device.F, "3195")]
        F195 = 3195,
        [PointInfo(Device.F, "3196")]
        F196 = 3196,
        [PointInfo(Device.F, "3197")]
        F197 = 3197,
        [PointInfo(Device.F, "3198")]
        F198 = 3198,
        [PointInfo(Device.F, "3199")]
        F199 = 3199,
        [PointInfo(Device.F, "3200")]
        F200 = 3200,
        [PointInfo(Device.F, "3201")]
        F201 = 3201,
        [PointInfo(Device.F, "3202")]
        F202 = 3202,
        [PointInfo(Device.F, "3203")]
        F203 = 3203,
        [PointInfo(Device.F, "3204")]
        F204 = 3204,
        [PointInfo(Device.F, "3205")]
        F205 = 3205,
        [PointInfo(Device.F, "3206")]
        F206 = 3206,
        [PointInfo(Device.F, "3207")]
        F207 = 3207,
        [PointInfo(Device.F, "3208")]
        F208 = 3208,
        [PointInfo(Device.F, "3209")]
        F209 = 3209,
        [PointInfo(Device.F, "3210")]
        F210 = 3210,
        [PointInfo(Device.F, "3211")]
        F211 = 3211,
        [PointInfo(Device.F, "3212")]
        F212 = 3212,
        [PointInfo(Device.F, "3213")]
        F213 = 3213,
        [PointInfo(Device.F, "3214")]
        F214 = 3214,
        [PointInfo(Device.F, "3215")]
        F215 = 3215,
        [PointInfo(Device.F, "3216")]
        F216 = 3216,
        [PointInfo(Device.F, "3217")]
        F217 = 3217,
        [PointInfo(Device.F, "3218")]
        F218 = 3218,
        [PointInfo(Device.F, "3219")]
        F219 = 3219,
        [PointInfo(Device.F, "3220")]
        F220 = 3220,
        [PointInfo(Device.F, "3221")]
        F221 = 3221,
        [PointInfo(Device.F, "3222")]
        F222 = 3222,
        [PointInfo(Device.F, "3223")]
        F223 = 3223,
        [PointInfo(Device.F, "3224")]
        F224 = 3224,
        [PointInfo(Device.F, "3225")]
        F225 = 3225,
        [PointInfo(Device.F, "3226")]
        F226 = 3226,
        [PointInfo(Device.F, "3227")]
        F227 = 3227,
        [PointInfo(Device.F, "3228")]
        F228 = 3228,
        [PointInfo(Device.F, "3229")]
        F229 = 3229,
        [PointInfo(Device.F, "3230")]
        F230 = 3230,
        [PointInfo(Device.F, "3231")]
        F231 = 3231,
        [PointInfo(Device.F, "3232")]
        F232 = 3232,
        [PointInfo(Device.F, "3233")]
        F233 = 3233,
        [PointInfo(Device.F, "3234")]
        F234 = 3234,
        [PointInfo(Device.F, "3235")]
        F235 = 3235,
        [PointInfo(Device.F, "3236")]
        F236 = 3236,
        [PointInfo(Device.F, "3237")]
        F237 = 3237,
        [PointInfo(Device.F, "3238")]
        F238 = 3238,
        [PointInfo(Device.F, "3239")]
        F239 = 3239,
        [PointInfo(Device.F, "3240")]
        F240 = 3240,
        [PointInfo(Device.F, "3241")]
        F241 = 3241,
        [PointInfo(Device.F, "3242")]
        F242 = 3242,
        [PointInfo(Device.F, "3243")]
        F243 = 3243,
        [PointInfo(Device.F, "3244")]
        F244 = 3244,
        [PointInfo(Device.F, "3245")]
        F245 = 3245,
        [PointInfo(Device.F, "3246")]
        F246 = 3246,
        [PointInfo(Device.F, "3247")]
        F247 = 3247,
        [PointInfo(Device.F, "3248")]
        F248 = 3248,
        [PointInfo(Device.F, "3249")]
        F249 = 3249,
        [PointInfo(Device.F, "3250")]
        F250 = 3250,
        [PointInfo(Device.F, "3251")]
        F251 = 3251,
        [PointInfo(Device.F, "3252")]
        F252 = 3252,
        [PointInfo(Device.F, "3253")]
        F253 = 3253,
        [PointInfo(Device.F, "3254")]
        F254 = 3254,
        [PointInfo(Device.F, "3255")]
        F255 = 3255,
        [PointInfo(Device.F, "3256")]
        F256 = 3256,
        [PointInfo(Device.F, "3257")]
        F257 = 3257,
        [PointInfo(Device.F, "3258")]
        F258 = 3258,
        [PointInfo(Device.F, "3259")]
        F259 = 3259,
        [PointInfo(Device.F, "3260")]
        F260 = 3260,
        [PointInfo(Device.F, "3261")]
        F261 = 3261,
        [PointInfo(Device.F, "3262")]
        F262 = 3262,
        [PointInfo(Device.F, "3263")]
        F263 = 3263,
        [PointInfo(Device.F, "3264")]
        F264 = 3264,
        [PointInfo(Device.F, "3265")]
        F265 = 3265,
        [PointInfo(Device.F, "3266")]
        F266 = 3266,
        [PointInfo(Device.F, "3267")]
        F267 = 3267,
        [PointInfo(Device.F, "3268")]
        F268 = 3268,
        [PointInfo(Device.F, "3269")]
        F269 = 3269,
        [PointInfo(Device.F, "3270")]
        F270 = 3270,
        [PointInfo(Device.F, "3271")]
        F271 = 3271,
        [PointInfo(Device.F, "3272")]
        F272 = 3272,
        [PointInfo(Device.F, "3273")]
        F273 = 3273,
        [PointInfo(Device.F, "3274")]
        F274 = 3274,
        [PointInfo(Device.F, "3275")]
        F275 = 3275,
        [PointInfo(Device.F, "3276")]
        F276 = 3276,
        [PointInfo(Device.F, "3277")]
        F277 = 3277,
        [PointInfo(Device.F, "3278")]
        F278 = 3278,
        [PointInfo(Device.F, "3279")]
        F279 = 3279,
        [PointInfo(Device.F, "3280")]
        F280 = 3280,
        [PointInfo(Device.F, "3281")]
        F281 = 3281,
        [PointInfo(Device.F, "3282")]
        F282 = 3282,
        [PointInfo(Device.F, "3283")]
        F283 = 3283,
        [PointInfo(Device.F, "3284")]
        F284 = 3284,
        [PointInfo(Device.F, "3285")]
        F285 = 3285,
        [PointInfo(Device.F, "3286")]
        F286 = 3286,
        [PointInfo(Device.F, "3287")]
        F287 = 3287,
        [PointInfo(Device.F, "3288")]
        F288 = 3288,
        [PointInfo(Device.F, "3289")]
        F289 = 3289,
        [PointInfo(Device.F, "3290")]
        F290 = 3290,
        [PointInfo(Device.F, "3291")]
        F291 = 3291,
        [PointInfo(Device.F, "3292")]
        F292 = 3292,
        [PointInfo(Device.F, "3293")]
        F293 = 3293,
        [PointInfo(Device.F, "3294")]
        F294 = 3294,
        [PointInfo(Device.F, "3295")]
        F295 = 3295,
        [PointInfo(Device.F, "3296")]
        F296 = 3296,
        [PointInfo(Device.F, "3297")]
        F297 = 3297,
        [PointInfo(Device.F, "3298")]
        F298 = 3298,
        [PointInfo(Device.F, "3299")]
        F299 = 3299,
        [PointInfo(Device.F, "3300")]
        F300 = 3300,
        [PointInfo(Device.F, "3301")]
        F301 = 3301,
        [PointInfo(Device.F, "3302")]
        F302 = 3302,
        [PointInfo(Device.F, "3303")]
        F303 = 3303,
        [PointInfo(Device.F, "3304")]
        F304 = 3304,
        [PointInfo(Device.F, "3305")]
        F305 = 3305,
        [PointInfo(Device.F, "3306")]
        F306 = 3306,
        [PointInfo(Device.F, "3307")]
        F307 = 3307,
        [PointInfo(Device.F, "3308")]
        F308 = 3308,
        [PointInfo(Device.F, "3309")]
        F309 = 3309,
        [PointInfo(Device.F, "3310")]
        F310 = 3310,
        [PointInfo(Device.F, "3311")]
        F311 = 3311,
        [PointInfo(Device.F, "3312")]
        F312 = 3312,
        [PointInfo(Device.F, "3313")]
        F313 = 3313,
        [PointInfo(Device.F, "3314")]
        F314 = 3314,
        [PointInfo(Device.F, "3315")]
        F315 = 3315,
        [PointInfo(Device.F, "3316")]
        F316 = 3316,
        [PointInfo(Device.F, "3317")]
        F317 = 3317,
        [PointInfo(Device.F, "3318")]
        F318 = 3318,
        [PointInfo(Device.F, "3319")]
        F319 = 3319,
        [PointInfo(Device.F, "3320")]
        F320 = 3320,
        [PointInfo(Device.F, "3321")]
        F321 = 3321,
        [PointInfo(Device.F, "3322")]
        F322 = 3322,
        [PointInfo(Device.F, "3323")]
        F323 = 3323,
        [PointInfo(Device.F, "3324")]
        F324 = 3324,
        [PointInfo(Device.F, "3325")]
        F325 = 3325,
        [PointInfo(Device.F, "3326")]
        F326 = 3326,
        [PointInfo(Device.F, "3327")]
        F327 = 3327,
        [PointInfo(Device.F, "3328")]
        F328 = 3328,
        [PointInfo(Device.F, "3329")]
        F329 = 3329,
        [PointInfo(Device.F, "3330")]
        F330 = 3330,
        [PointInfo(Device.F, "3331")]
        F331 = 3331,
        [PointInfo(Device.F, "3332")]
        F332 = 3332,
        [PointInfo(Device.F, "3333")]
        F333 = 3333,
        [PointInfo(Device.F, "3334")]
        F334 = 3334,
        [PointInfo(Device.F, "3335")]
        F335 = 3335,
        [PointInfo(Device.F, "3336")]
        F336 = 3336,
        [PointInfo(Device.F, "3337")]
        F337 = 3337,
        [PointInfo(Device.F, "3338")]
        F338 = 3338,
        [PointInfo(Device.F, "3339")]
        F339 = 3339,
        [PointInfo(Device.F, "3340")]
        F340 = 3340,
        [PointInfo(Device.F, "3341")]
        F341 = 3341,
        [PointInfo(Device.F, "3342")]
        F342 = 3342,
        [PointInfo(Device.F, "3343")]
        F343 = 3343,
        [PointInfo(Device.F, "3344")]
        F344 = 3344,
        [PointInfo(Device.F, "3345")]
        F345 = 3345,
        [PointInfo(Device.F, "3346")]
        F346 = 3346,
        [PointInfo(Device.F, "3347")]
        F347 = 3347,
        [PointInfo(Device.F, "3348")]
        F348 = 3348,
        [PointInfo(Device.F, "3349")]
        F349 = 3349,
        [PointInfo(Device.F, "3350")]
        F350 = 3350,
        [PointInfo(Device.F, "3351")]
        F351 = 3351,
        [PointInfo(Device.F, "3352")]
        F352 = 3352,
        [PointInfo(Device.F, "3353")]
        F353 = 3353,
        [PointInfo(Device.F, "3354")]
        F354 = 3354,
        [PointInfo(Device.F, "3355")]
        F355 = 3355,
        [PointInfo(Device.F, "3356")]
        F356 = 3356,
        [PointInfo(Device.F, "3357")]
        F357 = 3357,
        [PointInfo(Device.F, "3358")]
        F358 = 3358,
        [PointInfo(Device.F, "3359")]
        F359 = 3359,
        [PointInfo(Device.F, "3360")]
        F360 = 3360,
        [PointInfo(Device.F, "3361")]
        F361 = 3361,
        [PointInfo(Device.F, "3362")]
        F362 = 3362,
        [PointInfo(Device.F, "3363")]
        F363 = 3363,
        [PointInfo(Device.F, "3364")]
        F364 = 3364,
        [PointInfo(Device.F, "3365")]
        F365 = 3365,
        [PointInfo(Device.F, "3366")]
        F366 = 3366,
        [PointInfo(Device.F, "3367")]
        F367 = 3367,
        [PointInfo(Device.F, "3368")]
        F368 = 3368,
        [PointInfo(Device.F, "3369")]
        F369 = 3369,
        [PointInfo(Device.F, "3370")]
        F370 = 3370,
        [PointInfo(Device.F, "3371")]
        F371 = 3371,
        [PointInfo(Device.F, "3372")]
        F372 = 3372,
        [PointInfo(Device.F, "3373")]
        F373 = 3373,
        [PointInfo(Device.F, "3374")]
        F374 = 3374,
        [PointInfo(Device.F, "3375")]
        F375 = 3375,
        [PointInfo(Device.F, "3376")]
        F376 = 3376,
        [PointInfo(Device.F, "3377")]
        F377 = 3377,
        [PointInfo(Device.F, "3378")]
        F378 = 3378,
        [PointInfo(Device.F, "3379")]
        F379 = 3379,
        [PointInfo(Device.F, "3380")]
        F380 = 3380,
        [PointInfo(Device.F, "3381")]
        F381 = 3381,
        [PointInfo(Device.F, "3382")]
        F382 = 3382,
        [PointInfo(Device.F, "3383")]
        F383 = 3383,
        [PointInfo(Device.F, "3384")]
        F384 = 3384,
        [PointInfo(Device.F, "3385")]
        F385 = 3385,
        [PointInfo(Device.F, "3386")]
        F386 = 3386,
        [PointInfo(Device.F, "3387")]
        F387 = 3387,
        [PointInfo(Device.F, "3388")]
        F388 = 3388,
        [PointInfo(Device.F, "3389")]
        F389 = 3389,
        [PointInfo(Device.F, "3390")]
        F390 = 3390,
        [PointInfo(Device.F, "3391")]
        F391 = 3391,
        [PointInfo(Device.F, "3392")]
        F392 = 3392,
        [PointInfo(Device.F, "3393")]
        F393 = 3393,
        [PointInfo(Device.F, "3394")]
        F394 = 3394,
        [PointInfo(Device.F, "3395")]
        F395 = 3395,
        [PointInfo(Device.F, "3396")]
        F396 = 3396,
        [PointInfo(Device.F, "3397")]
        F397 = 3397,
        [PointInfo(Device.F, "3398")]
        F398 = 3398,
        [PointInfo(Device.F, "3399")]
        F399 = 3399,
        [PointInfo(Device.F, "3400")]
        F400 = 3400,
        [PointInfo(Device.F, "3401")]
        F401 = 3401,
        [PointInfo(Device.F, "3402")]
        F402 = 3402,
        [PointInfo(Device.F, "3403")]
        F403 = 3403,
        [PointInfo(Device.F, "3404")]
        F404 = 3404,
        [PointInfo(Device.F, "3405")]
        F405 = 3405,
        [PointInfo(Device.F, "3406")]
        F406 = 3406,
        [PointInfo(Device.F, "3407")]
        F407 = 3407,
        [PointInfo(Device.F, "3408")]
        F408 = 3408,
        [PointInfo(Device.F, "3409")]
        F409 = 3409,
        [PointInfo(Device.F, "3410")]
        F410 = 3410,
        [PointInfo(Device.F, "3411")]
        F411 = 3411,
        [PointInfo(Device.F, "3412")]
        F412 = 3412,
        [PointInfo(Device.F, "3413")]
        F413 = 3413,
        [PointInfo(Device.F, "3414")]
        F414 = 3414,
        [PointInfo(Device.F, "3415")]
        F415 = 3415,
        [PointInfo(Device.F, "3416")]
        F416 = 3416,
        [PointInfo(Device.F, "3417")]
        F417 = 3417,
        [PointInfo(Device.F, "3418")]
        F418 = 3418,
        [PointInfo(Device.F, "3419")]
        F419 = 3419,
        [PointInfo(Device.F, "3420")]
        F420 = 3420,
        [PointInfo(Device.F, "3421")]
        F421 = 3421,
        [PointInfo(Device.F, "3422")]
        F422 = 3422,
        [PointInfo(Device.F, "3423")]
        F423 = 3423,
        [PointInfo(Device.F, "3424")]
        F424 = 3424,
        [PointInfo(Device.F, "3425")]
        F425 = 3425,
        [PointInfo(Device.F, "3426")]
        F426 = 3426,
        [PointInfo(Device.F, "3427")]
        F427 = 3427,
        [PointInfo(Device.F, "3428")]
        F428 = 3428,
        [PointInfo(Device.F, "3429")]
        F429 = 3429,
        [PointInfo(Device.F, "3430")]
        F430 = 3430,
        [PointInfo(Device.F, "3431")]
        F431 = 3431,
        [PointInfo(Device.F, "3432")]
        F432 = 3432,
        [PointInfo(Device.F, "3433")]
        F433 = 3433,
        [PointInfo(Device.F, "3434")]
        F434 = 3434,
        [PointInfo(Device.F, "3435")]
        F435 = 3435,
        [PointInfo(Device.F, "3436")]
        F436 = 3436,
        [PointInfo(Device.F, "3437")]
        F437 = 3437,
        [PointInfo(Device.F, "3438")]
        F438 = 3438,
        [PointInfo(Device.F, "3439")]
        F439 = 3439,
        [PointInfo(Device.F, "3440")]
        F440 = 3440,
        [PointInfo(Device.F, "3441")]
        F441 = 3441,
        [PointInfo(Device.F, "3442")]
        F442 = 3442,
        [PointInfo(Device.F, "3443")]
        F443 = 3443,
        [PointInfo(Device.F, "3444")]
        F444 = 3444,
        [PointInfo(Device.F, "3445")]
        F445 = 3445,
        [PointInfo(Device.F, "3446")]
        F446 = 3446,
        [PointInfo(Device.F, "3447")]
        F447 = 3447,
        [PointInfo(Device.F, "3448")]
        F448 = 3448,
        [PointInfo(Device.F, "3449")]
        F449 = 3449,
        [PointInfo(Device.F, "3450")]
        F450 = 3450,
        [PointInfo(Device.F, "3451")]
        F451 = 3451,
        [PointInfo(Device.F, "3452")]
        F452 = 3452,
        [PointInfo(Device.F, "3453")]
        F453 = 3453,
        [PointInfo(Device.F, "3454")]
        F454 = 3454,
        [PointInfo(Device.F, "3455")]
        F455 = 3455,
        [PointInfo(Device.F, "3456")]
        F456 = 3456,
        [PointInfo(Device.F, "3457")]
        F457 = 3457,
        [PointInfo(Device.F, "3458")]
        F458 = 3458,
        [PointInfo(Device.F, "3459")]
        F459 = 3459,
        [PointInfo(Device.F, "3460")]
        F460 = 3460,
        [PointInfo(Device.F, "3461")]
        F461 = 3461,
        [PointInfo(Device.F, "3462")]
        F462 = 3462,
        [PointInfo(Device.F, "3463")]
        F463 = 3463,
        [PointInfo(Device.F, "3464")]
        F464 = 3464,
        [PointInfo(Device.F, "3465")]
        F465 = 3465,
        [PointInfo(Device.F, "3466")]
        F466 = 3466,
        [PointInfo(Device.F, "3467")]
        F467 = 3467,
        [PointInfo(Device.F, "3468")]
        F468 = 3468,
        [PointInfo(Device.F, "3469")]
        F469 = 3469,
        [PointInfo(Device.F, "3470")]
        F470 = 3470,
        [PointInfo(Device.F, "3471")]
        F471 = 3471,
        [PointInfo(Device.F, "3472")]
        F472 = 3472,
        [PointInfo(Device.F, "3473")]
        F473 = 3473,
        [PointInfo(Device.F, "3474")]
        F474 = 3474,
        [PointInfo(Device.F, "3475")]
        F475 = 3475,
        [PointInfo(Device.F, "3476")]
        F476 = 3476,
        [PointInfo(Device.F, "3477")]
        F477 = 3477,
        [PointInfo(Device.F, "3478")]
        F478 = 3478,
        [PointInfo(Device.F, "3479")]
        F479 = 3479,
        [PointInfo(Device.F, "3480")]
        F480 = 3480,
        [PointInfo(Device.F, "3481")]
        F481 = 3481,
        [PointInfo(Device.F, "3482")]
        F482 = 3482,
        [PointInfo(Device.F, "3483")]
        F483 = 3483,
        [PointInfo(Device.F, "3484")]
        F484 = 3484,
        [PointInfo(Device.F, "3485")]
        F485 = 3485,
        [PointInfo(Device.F, "3486")]
        F486 = 3486,
        [PointInfo(Device.F, "3487")]
        F487 = 3487,
        [PointInfo(Device.F, "3488")]
        F488 = 3488,
        [PointInfo(Device.F, "3489")]
        F489 = 3489,
        [PointInfo(Device.F, "3490")]
        F490 = 3490,
        [PointInfo(Device.F, "3491")]
        F491 = 3491,
        [PointInfo(Device.F, "3492")]
        F492 = 3492,
        [PointInfo(Device.F, "3493")]
        F493 = 3493,
        [PointInfo(Device.F, "3494")]
        F494 = 3494,
        [PointInfo(Device.F, "3495")]
        F495 = 3495,
        [PointInfo(Device.F, "3496")]
        F496 = 3496,
        [PointInfo(Device.F, "3497")]
        F497 = 3497,
        [PointInfo(Device.F, "3498")]
        F498 = 3498,
        [PointInfo(Device.F, "3499")]
        F499 = 3499,
        [PointInfo(Device.F, "3500")]
        F500 = 3500,
        [PointInfo(Device.F, "3501")]
        F501 = 3501,
        [PointInfo(Device.F, "3502")]
        F502 = 3502,
        [PointInfo(Device.F, "3503")]
        F503 = 3503,
        [PointInfo(Device.F, "3504")]
        F504 = 3504,
        [PointInfo(Device.F, "3505")]
        F505 = 3505,
        [PointInfo(Device.F, "3506")]
        F506 = 3506,
        [PointInfo(Device.F, "3507")]
        F507 = 3507,
        [PointInfo(Device.F, "3508")]
        F508 = 3508,
        [PointInfo(Device.F, "3509")]
        F509 = 3509,
        [PointInfo(Device.F, "3510")]
        F510 = 3510,
        [PointInfo(Device.F, "3511")]
        F511 = 3511,
        [PointInfo(Device.F, "3512")]
        F512 = 3512,
        [PointInfo(Device.F, "3513")]
        F513 = 3513,
        [PointInfo(Device.F, "3514")]
        F514 = 3514,
        [PointInfo(Device.F, "3515")]
        F515 = 3515,
        [PointInfo(Device.F, "3516")]
        F516 = 3516,
        [PointInfo(Device.F, "3517")]
        F517 = 3517,
        [PointInfo(Device.F, "3518")]
        F518 = 3518,
        [PointInfo(Device.F, "3519")]
        F519 = 3519,
        [PointInfo(Device.F, "3520")]
        F520 = 3520,
        [PointInfo(Device.F, "3521")]
        F521 = 3521,
        [PointInfo(Device.F, "3522")]
        F522 = 3522,
        [PointInfo(Device.F, "3523")]
        F523 = 3523,
        [PointInfo(Device.F, "3524")]
        F524 = 3524,
        [PointInfo(Device.F, "3525")]
        F525 = 3525,
        [PointInfo(Device.F, "3526")]
        F526 = 3526,
        [PointInfo(Device.F, "3527")]
        F527 = 3527,
        [PointInfo(Device.F, "3528")]
        F528 = 3528,
        [PointInfo(Device.F, "3529")]
        F529 = 3529,
        [PointInfo(Device.F, "3530")]
        F530 = 3530,
        [PointInfo(Device.F, "3531")]
        F531 = 3531,
        [PointInfo(Device.F, "3532")]
        F532 = 3532,
        [PointInfo(Device.F, "3533")]
        F533 = 3533,
        [PointInfo(Device.F, "3534")]
        F534 = 3534,
        [PointInfo(Device.F, "3535")]
        F535 = 3535,
        [PointInfo(Device.F, "3536")]
        F536 = 3536,
        [PointInfo(Device.F, "3537")]
        F537 = 3537,
        [PointInfo(Device.F, "3538")]
        F538 = 3538,
        [PointInfo(Device.F, "3539")]
        F539 = 3539,
        [PointInfo(Device.F, "3540")]
        F540 = 3540,
        [PointInfo(Device.F, "3541")]
        F541 = 3541,
        [PointInfo(Device.F, "3542")]
        F542 = 3542,
        [PointInfo(Device.F, "3543")]
        F543 = 3543,
        [PointInfo(Device.F, "3544")]
        F544 = 3544,
        [PointInfo(Device.F, "3545")]
        F545 = 3545,
        [PointInfo(Device.F, "3546")]
        F546 = 3546,
        [PointInfo(Device.F, "3547")]
        F547 = 3547,
        [PointInfo(Device.F, "3548")]
        F548 = 3548,
        [PointInfo(Device.F, "3549")]
        F549 = 3549,
        [PointInfo(Device.F, "3550")]
        F550 = 3550,
        [PointInfo(Device.F, "3551")]
        F551 = 3551,
        [PointInfo(Device.F, "3552")]
        F552 = 3552,
        [PointInfo(Device.F, "3553")]
        F553 = 3553,
        [PointInfo(Device.F, "3554")]
        F554 = 3554,
        [PointInfo(Device.F, "3555")]
        F555 = 3555,
        [PointInfo(Device.F, "3556")]
        F556 = 3556,
        [PointInfo(Device.F, "3557")]
        F557 = 3557,
        [PointInfo(Device.F, "3558")]
        F558 = 3558,
        [PointInfo(Device.F, "3559")]
        F559 = 3559,
        [PointInfo(Device.F, "3560")]
        F560 = 3560,
        [PointInfo(Device.F, "3561")]
        F561 = 3561,
        [PointInfo(Device.F, "3562")]
        F562 = 3562,
        [PointInfo(Device.F, "3563")]
        F563 = 3563,
        [PointInfo(Device.F, "3564")]
        F564 = 3564,
        [PointInfo(Device.F, "3565")]
        F565 = 3565,
        [PointInfo(Device.F, "3566")]
        F566 = 3566,
        [PointInfo(Device.F, "3567")]
        F567 = 3567,
        [PointInfo(Device.F, "3568")]
        F568 = 3568,
        [PointInfo(Device.F, "3569")]
        F569 = 3569,
        [PointInfo(Device.F, "3570")]
        F570 = 3570,
        [PointInfo(Device.F, "3571")]
        F571 = 3571,
        [PointInfo(Device.F, "3572")]
        F572 = 3572,
        [PointInfo(Device.F, "3573")]
        F573 = 3573,
        [PointInfo(Device.F, "3574")]
        F574 = 3574,
        [PointInfo(Device.F, "3575")]
        F575 = 3575,
        [PointInfo(Device.F, "3576")]
        F576 = 3576,
        [PointInfo(Device.F, "3577")]
        F577 = 3577,
        [PointInfo(Device.F, "3578")]
        F578 = 3578,
        [PointInfo(Device.F, "3579")]
        F579 = 3579,
        [PointInfo(Device.F, "3580")]
        F580 = 3580,
        [PointInfo(Device.F, "3581")]
        F581 = 3581,
        [PointInfo(Device.F, "3582")]
        F582 = 3582,
        [PointInfo(Device.F, "3583")]
        F583 = 3583,
        [PointInfo(Device.F, "3584")]
        F584 = 3584,
        [PointInfo(Device.F, "3585")]
        F585 = 3585,
        [PointInfo(Device.F, "3586")]
        F586 = 3586,
        [PointInfo(Device.F, "3587")]
        F587 = 3587,
        [PointInfo(Device.F, "3588")]
        F588 = 3588,
        [PointInfo(Device.F, "3589")]
        F589 = 3589,
        [PointInfo(Device.F, "3590")]
        F590 = 3590,
        [PointInfo(Device.F, "3591")]
        F591 = 3591,
        [PointInfo(Device.F, "3592")]
        F592 = 3592,
        [PointInfo(Device.F, "3593")]
        F593 = 3593,
        [PointInfo(Device.F, "3594")]
        F594 = 3594,
        [PointInfo(Device.F, "3595")]
        F595 = 3595,
        [PointInfo(Device.F, "3596")]
        F596 = 3596,
        [PointInfo(Device.F, "3597")]
        F597 = 3597,
        [PointInfo(Device.F, "3598")]
        F598 = 3598,
        [PointInfo(Device.F, "3599")]
        F599 = 3599,
        [PointInfo(Device.F, "3600")]
        F600 = 3600,
        [PointInfo(Device.F, "3601")]
        F601 = 3601,
        [PointInfo(Device.F, "3602")]
        F602 = 3602,
        [PointInfo(Device.F, "3603")]
        F603 = 3603,
        [PointInfo(Device.F, "3604")]
        F604 = 3604,
        [PointInfo(Device.F, "3605")]
        F605 = 3605,
        [PointInfo(Device.F, "3606")]
        F606 = 3606,
        [PointInfo(Device.F, "3607")]
        F607 = 3607,
        [PointInfo(Device.F, "3608")]
        F608 = 3608,
        [PointInfo(Device.F, "3609")]
        F609 = 3609,
        [PointInfo(Device.F, "3610")]
        F610 = 3610,
        [PointInfo(Device.F, "3611")]
        F611 = 3611,
        [PointInfo(Device.F, "3612")]
        F612 = 3612,
        [PointInfo(Device.F, "3613")]
        F613 = 3613,
        [PointInfo(Device.F, "3614")]
        F614 = 3614,
        [PointInfo(Device.F, "3615")]
        F615 = 3615,
        [PointInfo(Device.F, "3616")]
        F616 = 3616,
        [PointInfo(Device.F, "3617")]
        F617 = 3617,
        [PointInfo(Device.F, "3618")]
        F618 = 3618,
        [PointInfo(Device.F, "3619")]
        F619 = 3619,
        [PointInfo(Device.F, "3620")]
        F620 = 3620,
        [PointInfo(Device.F, "3621")]
        F621 = 3621,
        [PointInfo(Device.F, "3622")]
        F622 = 3622,
        [PointInfo(Device.F, "3623")]
        F623 = 3623,
        [PointInfo(Device.F, "3624")]
        F624 = 3624,
        [PointInfo(Device.F, "3625")]
        F625 = 3625,
        [PointInfo(Device.F, "3626")]
        F626 = 3626,
        [PointInfo(Device.F, "3627")]
        F627 = 3627,
        [PointInfo(Device.F, "3628")]
        F628 = 3628,
        [PointInfo(Device.F, "3629")]
        F629 = 3629,
        [PointInfo(Device.F, "3630")]
        F630 = 3630,
        [PointInfo(Device.F, "3631")]
        F631 = 3631,
        [PointInfo(Device.F, "3632")]
        F632 = 3632,
        [PointInfo(Device.F, "3633")]
        F633 = 3633,
        [PointInfo(Device.F, "3634")]
        F634 = 3634,
        [PointInfo(Device.F, "3635")]
        F635 = 3635,
        [PointInfo(Device.F, "3636")]
        F636 = 3636,
        [PointInfo(Device.F, "3637")]
        F637 = 3637,
        [PointInfo(Device.F, "3638")]
        F638 = 3638,
        [PointInfo(Device.F, "3639")]
        F639 = 3639,
        [PointInfo(Device.F, "3640")]
        F640 = 3640,
        [PointInfo(Device.F, "3641")]
        F641 = 3641,
        [PointInfo(Device.F, "3642")]
        F642 = 3642,
        [PointInfo(Device.F, "3643")]
        F643 = 3643,
        [PointInfo(Device.F, "3644")]
        F644 = 3644,
        [PointInfo(Device.F, "3645")]
        F645 = 3645,
        [PointInfo(Device.F, "3646")]
        F646 = 3646,
        [PointInfo(Device.F, "3647")]
        F647 = 3647,
        [PointInfo(Device.F, "3648")]
        F648 = 3648,
        [PointInfo(Device.F, "3649")]
        F649 = 3649,
        [PointInfo(Device.F, "3650")]
        F650 = 3650,
        [PointInfo(Device.F, "3651")]
        F651 = 3651,
        [PointInfo(Device.F, "3652")]
        F652 = 3652,
        [PointInfo(Device.F, "3653")]
        F653 = 3653,
        [PointInfo(Device.F, "3654")]
        F654 = 3654,
        [PointInfo(Device.F, "3655")]
        F655 = 3655,
        [PointInfo(Device.F, "3656")]
        F656 = 3656,
        [PointInfo(Device.F, "3657")]
        F657 = 3657,
        [PointInfo(Device.F, "3658")]
        F658 = 3658,
        [PointInfo(Device.F, "3659")]
        F659 = 3659,
        [PointInfo(Device.F, "3660")]
        F660 = 3660,
        [PointInfo(Device.F, "3661")]
        F661 = 3661,
        [PointInfo(Device.F, "3662")]
        F662 = 3662,
        [PointInfo(Device.F, "3663")]
        F663 = 3663,
        [PointInfo(Device.F, "3664")]
        F664 = 3664,
        [PointInfo(Device.F, "3665")]
        F665 = 3665,
        [PointInfo(Device.F, "3666")]
        F666 = 3666,
        [PointInfo(Device.F, "3667")]
        F667 = 3667,
        [PointInfo(Device.F, "3668")]
        F668 = 3668,
        [PointInfo(Device.F, "3669")]
        F669 = 3669,
        [PointInfo(Device.F, "3670")]
        F670 = 3670,
        [PointInfo(Device.F, "3671")]
        F671 = 3671,
        [PointInfo(Device.F, "3672")]
        F672 = 3672,
        [PointInfo(Device.F, "3673")]
        F673 = 3673,
        [PointInfo(Device.F, "3674")]
        F674 = 3674,
        [PointInfo(Device.F, "3675")]
        F675 = 3675,
        [PointInfo(Device.F, "3676")]
        F676 = 3676,
        [PointInfo(Device.F, "3677")]
        F677 = 3677,
        [PointInfo(Device.F, "3678")]
        F678 = 3678,
        [PointInfo(Device.F, "3679")]
        F679 = 3679,
        [PointInfo(Device.F, "3680")]
        F680 = 3680,
        [PointInfo(Device.F, "3681")]
        F681 = 3681,
        [PointInfo(Device.F, "3682")]
        F682 = 3682,
        [PointInfo(Device.F, "3683")]
        F683 = 3683,
        [PointInfo(Device.F, "3684")]
        F684 = 3684,
        [PointInfo(Device.F, "3685")]
        F685 = 3685,
        [PointInfo(Device.F, "3686")]
        F686 = 3686,
        [PointInfo(Device.F, "3687")]
        F687 = 3687,
        [PointInfo(Device.F, "3688")]
        F688 = 3688,
        [PointInfo(Device.F, "3689")]
        F689 = 3689,
        [PointInfo(Device.F, "3690")]
        F690 = 3690,
        [PointInfo(Device.F, "3691")]
        F691 = 3691,
        [PointInfo(Device.F, "3692")]
        F692 = 3692,
        [PointInfo(Device.F, "3693")]
        F693 = 3693,
        [PointInfo(Device.F, "3694")]
        F694 = 3694,
        [PointInfo(Device.F, "3695")]
        F695 = 3695,
        [PointInfo(Device.F, "3696")]
        F696 = 3696,
        [PointInfo(Device.F, "3697")]
        F697 = 3697,
        [PointInfo(Device.F, "3698")]
        F698 = 3698,
        [PointInfo(Device.F, "3699")]
        F699 = 3699,
        [PointInfo(Device.F, "3700")]
        F700 = 3700,
        [PointInfo(Device.F, "3701")]
        F701 = 3701,
        [PointInfo(Device.F, "3702")]
        F702 = 3702,
        [PointInfo(Device.F, "3703")]
        F703 = 3703,
        [PointInfo(Device.F, "3704")]
        F704 = 3704,
        [PointInfo(Device.F, "3705")]
        F705 = 3705,
        [PointInfo(Device.F, "3706")]
        F706 = 3706,
        [PointInfo(Device.F, "3707")]
        F707 = 3707,
        [PointInfo(Device.F, "3708")]
        F708 = 3708,
        [PointInfo(Device.F, "3709")]
        F709 = 3709,
        [PointInfo(Device.F, "3710")]
        F710 = 3710,
        [PointInfo(Device.F, "3711")]
        F711 = 3711,
        [PointInfo(Device.F, "3712")]
        F712 = 3712,
        [PointInfo(Device.F, "3713")]
        F713 = 3713,
        [PointInfo(Device.F, "3714")]
        F714 = 3714,
        [PointInfo(Device.F, "3715")]
        F715 = 3715,
        [PointInfo(Device.F, "3716")]
        F716 = 3716,
        [PointInfo(Device.F, "3717")]
        F717 = 3717,
        [PointInfo(Device.F, "3718")]
        F718 = 3718,
        [PointInfo(Device.F, "3719")]
        F719 = 3719,
        [PointInfo(Device.F, "3720")]
        F720 = 3720,
        [PointInfo(Device.F, "3721")]
        F721 = 3721,
        [PointInfo(Device.F, "3722")]
        F722 = 3722,
        [PointInfo(Device.F, "3723")]
        F723 = 3723,
        [PointInfo(Device.F, "3724")]
        F724 = 3724,
        [PointInfo(Device.F, "3725")]
        F725 = 3725,
        [PointInfo(Device.F, "3726")]
        F726 = 3726,
        [PointInfo(Device.F, "3727")]
        F727 = 3727,
        [PointInfo(Device.F, "3728")]
        F728 = 3728,
        [PointInfo(Device.F, "3729")]
        F729 = 3729,
        [PointInfo(Device.F, "3730")]
        F730 = 3730,
        [PointInfo(Device.F, "3731")]
        F731 = 3731,
        [PointInfo(Device.F, "3732")]
        F732 = 3732,
        [PointInfo(Device.F, "3733")]
        F733 = 3733,
        [PointInfo(Device.F, "3734")]
        F734 = 3734,
        [PointInfo(Device.F, "3735")]
        F735 = 3735,
        [PointInfo(Device.F, "3736")]
        F736 = 3736,
        [PointInfo(Device.F, "3737")]
        F737 = 3737,
        [PointInfo(Device.F, "3738")]
        F738 = 3738,
        [PointInfo(Device.F, "3739")]
        F739 = 3739,
        [PointInfo(Device.F, "3740")]
        F740 = 3740,
        [PointInfo(Device.F, "3741")]
        F741 = 3741,
        [PointInfo(Device.F, "3742")]
        F742 = 3742,
        [PointInfo(Device.F, "3743")]
        F743 = 3743,
        [PointInfo(Device.F, "3744")]
        F744 = 3744,
        [PointInfo(Device.F, "3745")]
        F745 = 3745,
        [PointInfo(Device.F, "3746")]
        F746 = 3746,
        [PointInfo(Device.F, "3747")]
        F747 = 3747,
        [PointInfo(Device.F, "3748")]
        F748 = 3748,
        [PointInfo(Device.F, "3749")]
        F749 = 3749,
        [PointInfo(Device.F, "3750")]
        F750 = 3750,
        [PointInfo(Device.F, "3751")]
        F751 = 3751,
        [PointInfo(Device.F, "3752")]
        F752 = 3752,
        [PointInfo(Device.F, "3753")]
        F753 = 3753,
        [PointInfo(Device.F, "3754")]
        F754 = 3754,
        [PointInfo(Device.F, "3755")]
        F755 = 3755,
        [PointInfo(Device.F, "3756")]
        F756 = 3756,
        [PointInfo(Device.F, "3757")]
        F757 = 3757,
        [PointInfo(Device.F, "3758")]
        F758 = 3758,
        [PointInfo(Device.F, "3759")]
        F759 = 3759,
        [PointInfo(Device.F, "3760")]
        F760 = 3760,
        [PointInfo(Device.F, "3761")]
        F761 = 3761,
        [PointInfo(Device.F, "3762")]
        F762 = 3762,
        [PointInfo(Device.F, "3763")]
        F763 = 3763,
        [PointInfo(Device.F, "3764")]
        F764 = 3764,
        [PointInfo(Device.F, "3765")]
        F765 = 3765,
        [PointInfo(Device.F, "3766")]
        F766 = 3766,
        [PointInfo(Device.F, "3767")]
        F767 = 3767,
        [PointInfo(Device.F, "3768")]
        F768 = 3768,
        [PointInfo(Device.F, "3769")]
        F769 = 3769,
        [PointInfo(Device.F, "3770")]
        F770 = 3770,
        [PointInfo(Device.F, "3771")]
        F771 = 3771,
        [PointInfo(Device.F, "3772")]
        F772 = 3772,
        [PointInfo(Device.F, "3773")]
        F773 = 3773,
        [PointInfo(Device.F, "3774")]
        F774 = 3774,
        [PointInfo(Device.F, "3775")]
        F775 = 3775,
        [PointInfo(Device.F, "3776")]
        F776 = 3776,
        [PointInfo(Device.F, "3777")]
        F777 = 3777,
        [PointInfo(Device.F, "3778")]
        F778 = 3778,
        [PointInfo(Device.F, "3779")]
        F779 = 3779,
        [PointInfo(Device.F, "3780")]
        F780 = 3780,
        [PointInfo(Device.F, "3781")]
        F781 = 3781,
        [PointInfo(Device.F, "3782")]
        F782 = 3782,
        [PointInfo(Device.F, "3783")]
        F783 = 3783,
        [PointInfo(Device.F, "3784")]
        F784 = 3784,
        [PointInfo(Device.F, "3785")]
        F785 = 3785,
        [PointInfo(Device.F, "3786")]
        F786 = 3786,
        [PointInfo(Device.F, "3787")]
        F787 = 3787,
        [PointInfo(Device.F, "3788")]
        F788 = 3788,
        [PointInfo(Device.F, "3789")]
        F789 = 3789,
        [PointInfo(Device.F, "3790")]
        F790 = 3790,
        [PointInfo(Device.F, "3791")]
        F791 = 3791,
        [PointInfo(Device.F, "3792")]
        F792 = 3792,
        [PointInfo(Device.F, "3793")]
        F793 = 3793,
        [PointInfo(Device.F, "3794")]
        F794 = 3794,
        [PointInfo(Device.F, "3795")]
        F795 = 3795,
        [PointInfo(Device.F, "3796")]
        F796 = 3796,
        [PointInfo(Device.F, "3797")]
        F797 = 3797,
        [PointInfo(Device.F, "3798")]
        F798 = 3798,
        [PointInfo(Device.F, "3799")]
        F799 = 3799,
        [PointInfo(Device.F, "3800")]
        F800 = 3800,
        [PointInfo(Device.F, "3801")]
        F801 = 3801,
        [PointInfo(Device.F, "3802")]
        F802 = 3802,
        [PointInfo(Device.F, "3803")]
        F803 = 3803,
        [PointInfo(Device.F, "3804")]
        F804 = 3804,
        [PointInfo(Device.F, "3805")]
        F805 = 3805,
        [PointInfo(Device.F, "3806")]
        F806 = 3806,
        [PointInfo(Device.F, "3807")]
        F807 = 3807,
        [PointInfo(Device.F, "3808")]
        F808 = 3808,
        [PointInfo(Device.F, "3809")]
        F809 = 3809,
        [PointInfo(Device.F, "3810")]
        F810 = 3810,
        [PointInfo(Device.F, "3811")]
        F811 = 3811,
        [PointInfo(Device.F, "3812")]
        F812 = 3812,
        [PointInfo(Device.F, "3813")]
        F813 = 3813,
        [PointInfo(Device.F, "3814")]
        F814 = 3814,
        [PointInfo(Device.F, "3815")]
        F815 = 3815,
        [PointInfo(Device.F, "3816")]
        F816 = 3816,
        [PointInfo(Device.F, "3817")]
        F817 = 3817,
        [PointInfo(Device.F, "3818")]
        F818 = 3818,
        [PointInfo(Device.F, "3819")]
        F819 = 3819,
        [PointInfo(Device.F, "3820")]
        F820 = 3820,
        [PointInfo(Device.F, "3821")]
        F821 = 3821,
        [PointInfo(Device.F, "3822")]
        F822 = 3822,
        [PointInfo(Device.F, "3823")]
        F823 = 3823,
        [PointInfo(Device.F, "3824")]
        F824 = 3824,
        [PointInfo(Device.F, "3825")]
        F825 = 3825,
        [PointInfo(Device.F, "3826")]
        F826 = 3826,
        [PointInfo(Device.F, "3827")]
        F827 = 3827,
        [PointInfo(Device.F, "3828")]
        F828 = 3828,
        [PointInfo(Device.F, "3829")]
        F829 = 3829,
        [PointInfo(Device.F, "3830")]
        F830 = 3830,
        [PointInfo(Device.F, "3831")]
        F831 = 3831,
        [PointInfo(Device.F, "3832")]
        F832 = 3832,
        [PointInfo(Device.F, "3833")]
        F833 = 3833,
        [PointInfo(Device.F, "3834")]
        F834 = 3834,
        [PointInfo(Device.F, "3835")]
        F835 = 3835,
        [PointInfo(Device.F, "3836")]
        F836 = 3836,
        [PointInfo(Device.F, "3837")]
        F837 = 3837,
        [PointInfo(Device.F, "3838")]
        F838 = 3838,
        [PointInfo(Device.F, "3839")]
        F839 = 3839,
        [PointInfo(Device.F, "3840")]
        F840 = 3840,
        [PointInfo(Device.F, "3841")]
        F841 = 3841,
        [PointInfo(Device.F, "3842")]
        F842 = 3842,
        [PointInfo(Device.F, "3843")]
        F843 = 3843,
        [PointInfo(Device.F, "3844")]
        F844 = 3844,
        [PointInfo(Device.F, "3845")]
        F845 = 3845,
        [PointInfo(Device.F, "3846")]
        F846 = 3846,
        [PointInfo(Device.F, "3847")]
        F847 = 3847,
        [PointInfo(Device.F, "3848")]
        F848 = 3848,
        [PointInfo(Device.F, "3849")]
        F849 = 3849,
        [PointInfo(Device.F, "3850")]
        F850 = 3850,
        [PointInfo(Device.F, "3851")]
        F851 = 3851,
        [PointInfo(Device.F, "3852")]
        F852 = 3852,
        [PointInfo(Device.F, "3853")]
        F853 = 3853,
        [PointInfo(Device.F, "3854")]
        F854 = 3854,
        [PointInfo(Device.F, "3855")]
        F855 = 3855,
        [PointInfo(Device.F, "3856")]
        F856 = 3856,
        [PointInfo(Device.F, "3857")]
        F857 = 3857,
        [PointInfo(Device.F, "3858")]
        F858 = 3858,
        [PointInfo(Device.F, "3859")]
        F859 = 3859,
        [PointInfo(Device.F, "3860")]
        F860 = 3860,
        [PointInfo(Device.F, "3861")]
        F861 = 3861,
        [PointInfo(Device.F, "3862")]
        F862 = 3862,
        [PointInfo(Device.F, "3863")]
        F863 = 3863,
        [PointInfo(Device.F, "3864")]
        F864 = 3864,
        [PointInfo(Device.F, "3865")]
        F865 = 3865,
        [PointInfo(Device.F, "3866")]
        F866 = 3866,
        [PointInfo(Device.F, "3867")]
        F867 = 3867,
        [PointInfo(Device.F, "3868")]
        F868 = 3868,
        [PointInfo(Device.F, "3869")]
        F869 = 3869,
        [PointInfo(Device.F, "3870")]
        F870 = 3870,
        [PointInfo(Device.F, "3871")]
        F871 = 3871,
        [PointInfo(Device.F, "3872")]
        F872 = 3872,
        [PointInfo(Device.F, "3873")]
        F873 = 3873,
        [PointInfo(Device.F, "3874")]
        F874 = 3874,
        [PointInfo(Device.F, "3875")]
        F875 = 3875,
        [PointInfo(Device.F, "3876")]
        F876 = 3876,
        [PointInfo(Device.F, "3877")]
        F877 = 3877,
        [PointInfo(Device.F, "3878")]
        F878 = 3878,
        [PointInfo(Device.F, "3879")]
        F879 = 3879,
        [PointInfo(Device.F, "3880")]
        F880 = 3880,
        [PointInfo(Device.F, "3881")]
        F881 = 3881,
        [PointInfo(Device.F, "3882")]
        F882 = 3882,
        [PointInfo(Device.F, "3883")]
        F883 = 3883,
        [PointInfo(Device.F, "3884")]
        F884 = 3884,
        [PointInfo(Device.F, "3885")]
        F885 = 3885,
        [PointInfo(Device.F, "3886")]
        F886 = 3886,
        [PointInfo(Device.F, "3887")]
        F887 = 3887,
        [PointInfo(Device.F, "3888")]
        F888 = 3888,
        [PointInfo(Device.F, "3889")]
        F889 = 3889,
        [PointInfo(Device.F, "3890")]
        F890 = 3890,
        [PointInfo(Device.F, "3891")]
        F891 = 3891,
        [PointInfo(Device.F, "3892")]
        F892 = 3892,
        [PointInfo(Device.F, "3893")]
        F893 = 3893,
        [PointInfo(Device.F, "3894")]
        F894 = 3894,
        [PointInfo(Device.F, "3895")]
        F895 = 3895,
        [PointInfo(Device.F, "3896")]
        F896 = 3896,
        [PointInfo(Device.F, "3897")]
        F897 = 3897,
        [PointInfo(Device.F, "3898")]
        F898 = 3898,
        [PointInfo(Device.F, "3899")]
        F899 = 3899,
        [PointInfo(Device.F, "3900")]
        F900 = 3900,
        [PointInfo(Device.F, "3901")]
        F901 = 3901,
        [PointInfo(Device.F, "3902")]
        F902 = 3902,
        [PointInfo(Device.F, "3903")]
        F903 = 3903,
        [PointInfo(Device.F, "3904")]
        F904 = 3904,
        [PointInfo(Device.F, "3905")]
        F905 = 3905,
        [PointInfo(Device.F, "3906")]
        F906 = 3906,
        [PointInfo(Device.F, "3907")]
        F907 = 3907,
        [PointInfo(Device.F, "3908")]
        F908 = 3908,
        [PointInfo(Device.F, "3909")]
        F909 = 3909,
        [PointInfo(Device.F, "3910")]
        F910 = 3910,
        [PointInfo(Device.F, "3911")]
        F911 = 3911,
        [PointInfo(Device.F, "3912")]
        F912 = 3912,
        [PointInfo(Device.F, "3913")]
        F913 = 3913,
        [PointInfo(Device.F, "3914")]
        F914 = 3914,
        [PointInfo(Device.F, "3915")]
        F915 = 3915,
        [PointInfo(Device.F, "3916")]
        F916 = 3916,
        [PointInfo(Device.F, "3917")]
        F917 = 3917,
        [PointInfo(Device.F, "3918")]
        F918 = 3918,
        [PointInfo(Device.F, "3919")]
        F919 = 3919,
        [PointInfo(Device.F, "3920")]
        F920 = 3920,
        [PointInfo(Device.F, "3921")]
        F921 = 3921,
        [PointInfo(Device.F, "3922")]
        F922 = 3922,
        [PointInfo(Device.F, "3923")]
        F923 = 3923,
        [PointInfo(Device.F, "3924")]
        F924 = 3924,
        [PointInfo(Device.F, "3925")]
        F925 = 3925,
        [PointInfo(Device.F, "3926")]
        F926 = 3926,
        [PointInfo(Device.F, "3927")]
        F927 = 3927,
        [PointInfo(Device.F, "3928")]
        F928 = 3928,
        [PointInfo(Device.F, "3929")]
        F929 = 3929,
        [PointInfo(Device.F, "3930")]
        F930 = 3930,
        [PointInfo(Device.D, "軸1軸錯誤編號")]
        D3104 = 13104,
        [PointInfo(Device.D, "軸1軸警報編號")]
        D3105 = 13105,
        [PointInfo(Device.D, "軸2軸錯誤編號")]
        D3204 = 13204,
        [PointInfo(Device.D, "軸2軸警報編號")]
        D3205 = 13205,
        [PointInfo(Device.D, "軸3軸錯誤編號")]
        D3304 = 13304,
        [PointInfo(Device.D, "軸3軸警報編號")]
        D3305 = 13305,
        [PointInfo(Device.D, "軸4軸錯誤編號")]
        D3404 = 13404,
        [PointInfo(Device.D, "軸4軸警報編號")]
        D3405 = 13405,
        [PointInfo(Device.D, "軸5軸錯誤編號")]
        D3504 = 13504,
        [PointInfo(Device.D, "軸5軸警報編號")]
        D3505 = 13505,
        [PointInfo(Device.D, "軸6軸錯誤編號")]
        D3604 = 13604,
        [PointInfo(Device.D, "軸6軸警報編號")]
        D3605 = 13605,
        [PointInfo(Device.D, "軸7軸錯誤編號")]
        D3704 = 13704,
        [PointInfo(Device.D, "軸7軸警報編號")]
        D3705 = 13705,
        [PointInfo(Device.D, "軸8軸錯誤編號")]
        D3804 = 13804,
        [PointInfo(Device.D, "軸8軸警報編號")]
        D3805 = 13805,
        [PointInfo(Device.D, "軸9軸錯誤編號")]
        D3904 = 13904,
        [PointInfo(Device.D, "軸9軸警報編號")]
        D3905 = 13905,
        [PointInfo(Device.D, "軸10軸錯誤編號")]
        D4004 = 14004,
        [PointInfo(Device.D, "軸10軸警報編號")]
        D4005 = 14005,
        [PointInfo(Device.D, "軸11軸錯誤編號")]
        D4104 = 14104,
        [PointInfo(Device.D, "軸11軸警報編號")]
        D4105 = 14105,
        [PointInfo(Device.D, "軸12軸錯誤編號")]
        D4204 = 14204,
        [PointInfo(Device.D, "軸12軸警報編號")]
        D4205 = 14205,
        [PointInfo(Device.D, "軸13軸錯誤編號")]
        D4304 = 14304,
        [PointInfo(Device.D, "軸13軸警報編號")]
        D4305 = 14305,
        [PointInfo(Device.D, "軸14軸錯誤編號")]
        D4404 = 14404,
        [PointInfo(Device.D, "軸14軸警報編號")]
        D4405 = 14405,
        [PointInfo(Device.D, "軸15軸錯誤編號")]
        D4504 = 14504,
        [PointInfo(Device.D, "軸15軸警報編號")]
        D4505 = 14505,
        [PointInfo(Device.D, "軸16軸錯誤編號")]
        D4604 = 14604,
        [PointInfo(Device.D, "軸16軸警報編號")]
        D4605 = 14605,
    }
}
