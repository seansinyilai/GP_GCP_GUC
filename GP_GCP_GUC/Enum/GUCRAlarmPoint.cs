using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    public enum GUCRAlarmPoint
    {
        [PointInfo(Device.F, "4000")]
        F000 = 4000,
        [PointInfo(Device.F, "4001")]
        F001 = 4001,
        [PointInfo(Device.F, "4002")]
        F002 = 4002,
        [PointInfo(Device.F, "4003")]
        F003 = 4003,
        [PointInfo(Device.F, "4004")]
        F004 = 4004,
        [PointInfo(Device.F, "4005")]
        F005 = 4005,
        [PointInfo(Device.F, "4006")]
        F006 = 4006,
        [PointInfo(Device.F, "4007")]
        F007 = 4007,
        [PointInfo(Device.F, "4008")]
        F008 = 4008,
        [PointInfo(Device.F, "4009")]
        F009 = 4009,
        [PointInfo(Device.F, "4010")]
        F010 = 4010,
        [PointInfo(Device.F, "4011")]
        F011 = 4011,
        [PointInfo(Device.F, "4012")]
        F012 = 4012,
        [PointInfo(Device.F, "4013")]
        F013 = 4013,
        [PointInfo(Device.F, "4014")]
        F014 = 4014,
        [PointInfo(Device.F, "4015")]
        F015 = 4015,
        [PointInfo(Device.F, "4016")]
        F016 = 4016,
        [PointInfo(Device.F, "4017")]
        F017 = 4017,
        [PointInfo(Device.F, "4018")]
        F018 = 4018,
        [PointInfo(Device.F, "4019")]
        F019 = 4019,
        [PointInfo(Device.F, "4020")]
        F020 = 4020,
        [PointInfo(Device.F, "4021")]
        F021 = 4021,
        [PointInfo(Device.F, "4022")]
        F022 = 4022,
        [PointInfo(Device.F, "4023")]
        F023 = 4023,
        [PointInfo(Device.F, "4024")]
        F024 = 4024,
        [PointInfo(Device.F, "4025")]
        F025 = 4025,
        [PointInfo(Device.F, "4026")]
        F026 = 4026,
        [PointInfo(Device.F, "4027")]
        F027 = 4027,
        [PointInfo(Device.F, "4028")]
        F028 = 4028,
        [PointInfo(Device.F, "4029")]
        F029 = 4029,
        [PointInfo(Device.F, "4030")]
        F030 = 4030,
        [PointInfo(Device.F, "4031")]
        F031 = 4031,
        [PointInfo(Device.F, "4032")]
        F032 = 4032,
        [PointInfo(Device.F, "4033")]
        F033 = 4033,
        [PointInfo(Device.F, "4034")]
        F034 = 4034,
        [PointInfo(Device.F, "4035")]
        F035 = 4035,
        [PointInfo(Device.F, "4036")]
        F036 = 4036,
        [PointInfo(Device.F, "4037")]
        F037 = 4037,
        [PointInfo(Device.F, "4038")]
        F038 = 4038,
        [PointInfo(Device.F, "4039")]
        F039 = 4039,
        [PointInfo(Device.F, "4040")]
        F040 = 4040,
        [PointInfo(Device.F, "4041")]
        F041 = 4041,
        [PointInfo(Device.F, "4042")]
        F042 = 4042,
        [PointInfo(Device.F, "4043")]
        F043 = 4043,
        [PointInfo(Device.F, "4044")]
        F044 = 4044,
        [PointInfo(Device.F, "4045")]
        F045 = 4045,
        [PointInfo(Device.F, "4046")]
        F046 = 4046,
        [PointInfo(Device.F, "4047")]
        F047 = 4047,
        [PointInfo(Device.F, "4048")]
        F048 = 4048,
        [PointInfo(Device.F, "4049")]
        F049 = 4049,
        [PointInfo(Device.F, "4050")]
        F050 = 4050,
        [PointInfo(Device.F, "4051")]
        F051 = 4051,
        [PointInfo(Device.F, "4052")]
        F052 = 4052,
        [PointInfo(Device.F, "4053")]
        F053 = 4053,
        [PointInfo(Device.F, "4054")]
        F054 = 4054,
        [PointInfo(Device.F, "4055")]
        F055 = 4055,
        [PointInfo(Device.F, "4056")]
        F056 = 4056,
        [PointInfo(Device.F, "4057")]
        F057 = 4057,
        [PointInfo(Device.F, "4058")]
        F058 = 4058,
        [PointInfo(Device.F, "4059")]
        F059 = 4059,
        [PointInfo(Device.F, "4060")]
        F060 = 4060,
        [PointInfo(Device.F, "4061")]
        F061 = 4061,
        [PointInfo(Device.F, "4062")]
        F062 = 4062,
        [PointInfo(Device.F, "4063")]
        F063 = 4063,
        [PointInfo(Device.F, "4064")]
        F064 = 4064,
        [PointInfo(Device.F, "4065")]
        F065 = 4065,
        [PointInfo(Device.F, "4066")]
        F066 = 4066,
        [PointInfo(Device.F, "4067")]
        F067 = 4067,
        [PointInfo(Device.F, "4068")]
        F068 = 4068,
        [PointInfo(Device.F, "4069")]
        F069 = 4069,
        [PointInfo(Device.F, "4070")]
        F070 = 4070,
        [PointInfo(Device.F, "4071")]
        F071 = 4071,
        [PointInfo(Device.F, "4072")]
        F072 = 4072,
        [PointInfo(Device.F, "4073")]
        F073 = 4073,
        [PointInfo(Device.F, "4074")]
        F074 = 4074,
        [PointInfo(Device.F, "4075")]
        F075 = 4075,
        [PointInfo(Device.F, "4076")]
        F076 = 4076,
        [PointInfo(Device.F, "4077")]
        F077 = 4077,
        [PointInfo(Device.F, "4078")]
        F078 = 4078,
        [PointInfo(Device.F, "4079")]
        F079 = 4079,
        [PointInfo(Device.F, "4080")]
        F080 = 4080,
        [PointInfo(Device.F, "4081")]
        F081 = 4081,
        [PointInfo(Device.F, "4082")]
        F082 = 4082,
        [PointInfo(Device.F, "4083")]
        F083 = 4083,
        [PointInfo(Device.F, "4084")]
        F084 = 4084,
        [PointInfo(Device.F, "4085")]
        F085 = 4085,
        [PointInfo(Device.F, "4086")]
        F086 = 4086,
        [PointInfo(Device.F, "4087")]
        F087 = 4087,
        [PointInfo(Device.F, "4088")]
        F088 = 4088,
        [PointInfo(Device.F, "4089")]
        F089 = 4089,
        [PointInfo(Device.F, "4090")]
        F090 = 4090,
        [PointInfo(Device.F, "4091")]
        F091 = 4091,
        [PointInfo(Device.F, "4092")]
        F092 = 4092,
        [PointInfo(Device.F, "4093")]
        F093 = 4093,
        [PointInfo(Device.F, "4094")]
        F094 = 4094,
        [PointInfo(Device.F, "4095")]
        F095 = 4095,
        [PointInfo(Device.F, "4096")]
        F096 = 4096,
        [PointInfo(Device.F, "4097")]
        F097 = 4097,
        [PointInfo(Device.F, "4098")]
        F098 = 4098,
        [PointInfo(Device.F, "4099")]
        F099 = 4099,
        [PointInfo(Device.F, "4100")]
        F100 = 4100,
        [PointInfo(Device.F, "4101")]
        F101 = 4101,
        [PointInfo(Device.F, "4102")]
        F102 = 4102,
        [PointInfo(Device.F, "4103")]
        F103 = 4103,
        [PointInfo(Device.F, "4104")]
        F104 = 4104,
        [PointInfo(Device.F, "4105")]
        F105 = 4105,
        [PointInfo(Device.F, "4106")]
        F106 = 4106,
        [PointInfo(Device.F, "4107")]
        F107 = 4107,
        [PointInfo(Device.F, "4108")]
        F108 = 4108,
        [PointInfo(Device.F, "4109")]
        F109 = 4109,
        [PointInfo(Device.F, "4110")]
        F110 = 4110,
        [PointInfo(Device.F, "4111")]
        F111 = 4111,
        [PointInfo(Device.F, "4112")]
        F112 = 4112,
        [PointInfo(Device.F, "4113")]
        F113 = 4113,
        [PointInfo(Device.F, "4114")]
        F114 = 4114,
        [PointInfo(Device.F, "4115")]
        F115 = 4115,
        [PointInfo(Device.F, "4116")]
        F116 = 4116,
        [PointInfo(Device.F, "4117")]
        F117 = 4117,
        [PointInfo(Device.F, "4118")]
        F118 = 4118,
        [PointInfo(Device.F, "4119")]
        F119 = 4119,
        [PointInfo(Device.F, "4120")]
        F120 = 4120,
        [PointInfo(Device.F, "4121")]
        F121 = 4121,
        [PointInfo(Device.F, "4122")]
        F122 = 4122,
        [PointInfo(Device.F, "4123")]
        F123 = 4123,
        [PointInfo(Device.F, "4124")]
        F124 = 4124,
        [PointInfo(Device.F, "4125")]
        F125 = 4125,
        [PointInfo(Device.F, "4126")]
        F126 = 4126,
        [PointInfo(Device.F, "4127")]
        F127 = 4127,
        [PointInfo(Device.F, "4128")]
        F128 = 4128,
        [PointInfo(Device.F, "4129")]
        F129 = 4129,
        [PointInfo(Device.F, "4130")]
        F130 = 4130,
        [PointInfo(Device.F, "4131")]
        F131 = 4131,
        [PointInfo(Device.F, "4132")]
        F132 = 4132,
        [PointInfo(Device.F, "4133")]
        F133 = 4133,
        [PointInfo(Device.F, "4134")]
        F134 = 4134,
        [PointInfo(Device.F, "4135")]
        F135 = 4135,
        [PointInfo(Device.F, "4136")]
        F136 = 4136,
        [PointInfo(Device.F, "4137")]
        F137 = 4137,
        [PointInfo(Device.F, "4138")]
        F138 = 4138,
        [PointInfo(Device.F, "4139")]
        F139 = 4139,
        [PointInfo(Device.F, "4140")]
        F140 = 4140,
        [PointInfo(Device.F, "4141")]
        F141 = 4141,
        [PointInfo(Device.F, "4142")]
        F142 = 4142,
        [PointInfo(Device.F, "4143")]
        F143 = 4143,
        [PointInfo(Device.F, "4144")]
        F144 = 4144,
        [PointInfo(Device.F, "4145")]
        F145 = 4145,
        [PointInfo(Device.F, "4146")]
        F146 = 4146,
        [PointInfo(Device.F, "4147")]
        F147 = 4147,
        [PointInfo(Device.F, "4148")]
        F148 = 4148,
        [PointInfo(Device.F, "4149")]
        F149 = 4149,
        [PointInfo(Device.F, "4150")]
        F150 = 4150,
        [PointInfo(Device.F, "4151")]
        F151 = 4151,
        [PointInfo(Device.F, "4152")]
        F152 = 4152,
        [PointInfo(Device.F, "4153")]
        F153 = 4153,
        [PointInfo(Device.F, "4154")]
        F154 = 4154,
        [PointInfo(Device.F, "4155")]
        F155 = 4155,
        [PointInfo(Device.F, "4156")]
        F156 = 4156,
        [PointInfo(Device.F, "4157")]
        F157 = 4157,
        [PointInfo(Device.F, "4158")]
        F158 = 4158,
        [PointInfo(Device.F, "4159")]
        F159 = 4159,
        [PointInfo(Device.F, "4160")]
        F160 = 4160,
        [PointInfo(Device.F, "4161")]
        F161 = 4161,
        [PointInfo(Device.F, "4162")]
        F162 = 4162,
        [PointInfo(Device.F, "4163")]
        F163 = 4163,
        [PointInfo(Device.F, "4164")]
        F164 = 4164,
        [PointInfo(Device.F, "4165")]
        F165 = 4165,
        [PointInfo(Device.F, "4166")]
        F166 = 4166,
        [PointInfo(Device.F, "4167")]
        F167 = 4167,
        [PointInfo(Device.F, "4168")]
        F168 = 4168,
        [PointInfo(Device.F, "4169")]
        F169 = 4169,
        [PointInfo(Device.F, "4170")]
        F170 = 4170,
        [PointInfo(Device.F, "4171")]
        F171 = 4171,
        [PointInfo(Device.F, "4172")]
        F172 = 4172,
        [PointInfo(Device.F, "4173")]
        F173 = 4173,
        [PointInfo(Device.F, "4174")]
        F174 = 4174,
        [PointInfo(Device.F, "4175")]
        F175 = 4175,
        [PointInfo(Device.F, "4176")]
        F176 = 4176,
        [PointInfo(Device.F, "4177")]
        F177 = 4177,
        [PointInfo(Device.F, "4178")]
        F178 = 4178,
        [PointInfo(Device.F, "4179")]
        F179 = 4179,
        [PointInfo(Device.F, "4180")]
        F180 = 4180,
        [PointInfo(Device.F, "4181")]
        F181 = 4181,
        [PointInfo(Device.F, "4182")]
        F182 = 4182,
        [PointInfo(Device.F, "4183")]
        F183 = 4183,
        [PointInfo(Device.F, "4184")]
        F184 = 4184,
        [PointInfo(Device.F, "4185")]
        F185 = 4185,
        [PointInfo(Device.F, "4186")]
        F186 = 4186,
        [PointInfo(Device.F, "4187")]
        F187 = 4187,
        [PointInfo(Device.F, "4188")]
        F188 = 4188,
        [PointInfo(Device.F, "4189")]
        F189 = 4189,
        [PointInfo(Device.F, "4190")]
        F190 = 4190,
        [PointInfo(Device.F, "4191")]
        F191 = 4191,
        [PointInfo(Device.F, "4192")]
        F192 = 4192,
        [PointInfo(Device.F, "4193")]
        F193 = 4193,
        [PointInfo(Device.F, "4194")]
        F194 = 4194,
        [PointInfo(Device.F, "4195")]
        F195 = 4195,
        [PointInfo(Device.F, "4196")]
        F196 = 4196,
        [PointInfo(Device.F, "4197")]
        F197 = 4197,
        [PointInfo(Device.F, "4198")]
        F198 = 4198,
        [PointInfo(Device.F, "4199")]
        F199 = 4199,
        [PointInfo(Device.F, "4200")]
        F200 = 4200,
        [PointInfo(Device.F, "4201")]
        F201 = 4201,
        [PointInfo(Device.F, "4202")]
        F202 = 4202,
        [PointInfo(Device.F, "4203")]
        F203 = 4203,
        [PointInfo(Device.F, "4204")]
        F204 = 4204,
        [PointInfo(Device.F, "4205")]
        F205 = 4205,
        [PointInfo(Device.F, "4206")]
        F206 = 4206,
        [PointInfo(Device.F, "4207")]
        F207 = 4207,
        [PointInfo(Device.F, "4208")]
        F208 = 4208,
        [PointInfo(Device.F, "4209")]
        F209 = 4209,
        [PointInfo(Device.F, "4210")]
        F210 = 4210,
        [PointInfo(Device.F, "4211")]
        F211 = 4211,
        [PointInfo(Device.F, "4212")]
        F212 = 4212,
        [PointInfo(Device.F, "4213")]
        F213 = 4213,
        [PointInfo(Device.F, "4214")]
        F214 = 4214,
        [PointInfo(Device.F, "4215")]
        F215 = 4215,
        [PointInfo(Device.F, "4216")]
        F216 = 4216,
        [PointInfo(Device.F, "4217")]
        F217 = 4217,
        [PointInfo(Device.F, "4218")]
        F218 = 4218,
        [PointInfo(Device.F, "4219")]
        F219 = 4219,
        [PointInfo(Device.F, "4220")]
        F220 = 4220,
        [PointInfo(Device.F, "4221")]
        F221 = 4221,
        [PointInfo(Device.F, "4222")]
        F222 = 4222,
        [PointInfo(Device.F, "4223")]
        F223 = 4223,
        [PointInfo(Device.F, "4224")]
        F224 = 4224,
        [PointInfo(Device.F, "4225")]
        F225 = 4225,
        [PointInfo(Device.F, "4226")]
        F226 = 4226,
        [PointInfo(Device.F, "4227")]
        F227 = 4227,
        [PointInfo(Device.F, "4228")]
        F228 = 4228,
        [PointInfo(Device.F, "4229")]
        F229 = 4229,
        [PointInfo(Device.F, "4230")]
        F230 = 4230,
        [PointInfo(Device.F, "4231")]
        F231 = 4231,
        [PointInfo(Device.F, "4232")]
        F232 = 4232,
        [PointInfo(Device.F, "4233")]
        F233 = 4233,
        [PointInfo(Device.F, "4234")]
        F234 = 4234,
        [PointInfo(Device.F, "4235")]
        F235 = 4235,
        [PointInfo(Device.F, "4236")]
        F236 = 4236,
        [PointInfo(Device.F, "4237")]
        F237 = 4237,
        [PointInfo(Device.F, "4238")]
        F238 = 4238,
        [PointInfo(Device.F, "4239")]
        F239 = 4239,
        [PointInfo(Device.F, "4240")]
        F240 = 4240,
        [PointInfo(Device.F, "4241")]
        F241 = 4241,
        [PointInfo(Device.F, "4242")]
        F242 = 4242,
        [PointInfo(Device.F, "4243")]
        F243 = 4243,
        [PointInfo(Device.F, "4244")]
        F244 = 4244,
        [PointInfo(Device.F, "4245")]
        F245 = 4245,
        [PointInfo(Device.F, "4246")]
        F246 = 4246,
        [PointInfo(Device.F, "4247")]
        F247 = 4247,
        [PointInfo(Device.F, "4248")]
        F248 = 4248,
        [PointInfo(Device.F, "4249")]
        F249 = 4249,
        [PointInfo(Device.F, "4250")]
        F250 = 4250,
        [PointInfo(Device.F, "4251")]
        F251 = 4251,
        [PointInfo(Device.F, "4252")]
        F252 = 4252,
        [PointInfo(Device.F, "4253")]
        F253 = 4253,
        [PointInfo(Device.F, "4254")]
        F254 = 4254,
        [PointInfo(Device.F, "4255")]
        F255 = 4255,
        [PointInfo(Device.F, "4256")]
        F256 = 4256,
        [PointInfo(Device.F, "4257")]
        F257 = 4257,
        [PointInfo(Device.F, "4258")]
        F258 = 4258,
        [PointInfo(Device.F, "4259")]
        F259 = 4259,
        [PointInfo(Device.F, "4260")]
        F260 = 4260,
        [PointInfo(Device.F, "4261")]
        F261 = 4261,
        [PointInfo(Device.F, "4262")]
        F262 = 4262,
        [PointInfo(Device.F, "4263")]
        F263 = 4263,
        [PointInfo(Device.F, "4264")]
        F264 = 4264,
        [PointInfo(Device.F, "4265")]
        F265 = 4265,
        [PointInfo(Device.F, "4266")]
        F266 = 4266,
        [PointInfo(Device.F, "4267")]
        F267 = 4267,
        [PointInfo(Device.F, "4268")]
        F268 = 4268,
        [PointInfo(Device.F, "4269")]
        F269 = 4269,
        [PointInfo(Device.F, "4270")]
        F270 = 4270,
        [PointInfo(Device.F, "4271")]
        F271 = 4271,
        [PointInfo(Device.F, "4272")]
        F272 = 4272,
        [PointInfo(Device.F, "4273")]
        F273 = 4273,
        [PointInfo(Device.F, "4274")]
        F274 = 4274,
        [PointInfo(Device.F, "4275")]
        F275 = 4275,
        [PointInfo(Device.F, "4276")]
        F276 = 4276,
        [PointInfo(Device.F, "4277")]
        F277 = 4277,
        [PointInfo(Device.F, "4278")]
        F278 = 4278,
        [PointInfo(Device.F, "4279")]
        F279 = 4279,
        [PointInfo(Device.F, "4280")]
        F280 = 4280,
        [PointInfo(Device.F, "4281")]
        F281 = 4281,
        [PointInfo(Device.F, "4282")]
        F282 = 4282,
        [PointInfo(Device.F, "4283")]
        F283 = 4283,
        [PointInfo(Device.F, "4284")]
        F284 = 4284,
        [PointInfo(Device.F, "4285")]
        F285 = 4285,
        [PointInfo(Device.F, "4286")]
        F286 = 4286,
        [PointInfo(Device.F, "4287")]
        F287 = 4287,
        [PointInfo(Device.F, "4288")]
        F288 = 4288,
        [PointInfo(Device.F, "4289")]
        F289 = 4289,
        [PointInfo(Device.F, "4290")]
        F290 = 4290,
        [PointInfo(Device.F, "4291")]
        F291 = 4291,
        [PointInfo(Device.F, "4292")]
        F292 = 4292,
        [PointInfo(Device.F, "4293")]
        F293 = 4293,
        [PointInfo(Device.F, "4294")]
        F294 = 4294,
        [PointInfo(Device.F, "4295")]
        F295 = 4295,
        [PointInfo(Device.F, "4296")]
        F296 = 4296,
        [PointInfo(Device.F, "4297")]
        F297 = 4297,
        [PointInfo(Device.F, "4298")]
        F298 = 4298,
        [PointInfo(Device.F, "4299")]
        F299 = 4299,
        [PointInfo(Device.F, "4300")]
        F300 = 4300,
        [PointInfo(Device.F, "4301")]
        F301 = 4301,
        [PointInfo(Device.F, "4302")]
        F302 = 4302,
        [PointInfo(Device.F, "4303")]
        F303 = 4303,
        [PointInfo(Device.F, "4304")]
        F304 = 4304,
        [PointInfo(Device.F, "4305")]
        F305 = 4305,
        [PointInfo(Device.F, "4306")]
        F306 = 4306,
        [PointInfo(Device.F, "4307")]
        F307 = 4307,
        [PointInfo(Device.F, "4308")]
        F308 = 4308,
        [PointInfo(Device.F, "4309")]
        F309 = 4309,
        [PointInfo(Device.F, "4310")]
        F310 = 4310,
        [PointInfo(Device.F, "4311")]
        F311 = 4311,
        [PointInfo(Device.F, "4312")]
        F312 = 4312,
        [PointInfo(Device.F, "4313")]
        F313 = 4313,
        [PointInfo(Device.F, "4314")]
        F314 = 4314,
        [PointInfo(Device.F, "4315")]
        F315 = 4315,
        [PointInfo(Device.F, "4316")]
        F316 = 4316,
        [PointInfo(Device.F, "4317")]
        F317 = 4317,
        [PointInfo(Device.F, "4318")]
        F318 = 4318,
        [PointInfo(Device.F, "4319")]
        F319 = 4319,
        [PointInfo(Device.F, "4320")]
        F320 = 4320,
        [PointInfo(Device.F, "4321")]
        F321 = 4321,
        [PointInfo(Device.F, "4322")]
        F322 = 4322,
        [PointInfo(Device.F, "4323")]
        F323 = 4323,
        [PointInfo(Device.F, "4324")]
        F324 = 4324,
        [PointInfo(Device.F, "4325")]
        F325 = 4325,
        [PointInfo(Device.F, "4326")]
        F326 = 4326,
        [PointInfo(Device.F, "4327")]
        F327 = 4327,
        [PointInfo(Device.F, "4328")]
        F328 = 4328,
        [PointInfo(Device.F, "4329")]
        F329 = 4329,
        [PointInfo(Device.F, "4330")]
        F330 = 4330,
        [PointInfo(Device.F, "4331")]
        F331 = 4331,
        [PointInfo(Device.F, "4332")]
        F332 = 4332,
        [PointInfo(Device.F, "4333")]
        F333 = 4333,
        [PointInfo(Device.F, "4334")]
        F334 = 4334,
        [PointInfo(Device.F, "4335")]
        F335 = 4335,
        [PointInfo(Device.F, "4336")]
        F336 = 4336,
        [PointInfo(Device.F, "4337")]
        F337 = 4337,
        [PointInfo(Device.F, "4338")]
        F338 = 4338,
        [PointInfo(Device.F, "4339")]
        F339 = 4339,
        [PointInfo(Device.F, "4340")]
        F340 = 4340,
        [PointInfo(Device.F, "4341")]
        F341 = 4341,
        [PointInfo(Device.F, "4342")]
        F342 = 4342,
        [PointInfo(Device.F, "4343")]
        F343 = 4343,
        [PointInfo(Device.F, "4344")]
        F344 = 4344,
        [PointInfo(Device.F, "4345")]
        F345 = 4345,
        [PointInfo(Device.F, "4346")]
        F346 = 4346,
        [PointInfo(Device.F, "4347")]
        F347 = 4347,
        [PointInfo(Device.F, "4348")]
        F348 = 4348,
        [PointInfo(Device.F, "4349")]
        F349 = 4349,
        [PointInfo(Device.F, "4350")]
        F350 = 4350,
        [PointInfo(Device.F, "4351")]
        F351 = 4351,
        [PointInfo(Device.F, "4352")]
        F352 = 4352,
        [PointInfo(Device.F, "4353")]
        F353 = 4353,
        [PointInfo(Device.F, "4354")]
        F354 = 4354,
        [PointInfo(Device.F, "4355")]
        F355 = 4355,
        [PointInfo(Device.F, "4356")]
        F356 = 4356,
        [PointInfo(Device.F, "4357")]
        F357 = 4357,
        [PointInfo(Device.F, "4358")]
        F358 = 4358,
        [PointInfo(Device.F, "4359")]
        F359 = 4359,
        [PointInfo(Device.F, "4360")]
        F360 = 4360,
        [PointInfo(Device.F, "4361")]
        F361 = 4361,
        [PointInfo(Device.F, "4362")]
        F362 = 4362,
        [PointInfo(Device.F, "4363")]
        F363 = 4363,
        [PointInfo(Device.F, "4364")]
        F364 = 4364,
        [PointInfo(Device.F, "4365")]
        F365 = 4365,
        [PointInfo(Device.F, "4366")]
        F366 = 4366,
        [PointInfo(Device.F, "4367")]
        F367 = 4367,
        [PointInfo(Device.F, "4368")]
        F368 = 4368,
        [PointInfo(Device.F, "4369")]
        F369 = 4369,
        [PointInfo(Device.F, "4370")]
        F370 = 4370,
        [PointInfo(Device.F, "4371")]
        F371 = 4371,
        [PointInfo(Device.F, "4372")]
        F372 = 4372,
        [PointInfo(Device.F, "4373")]
        F373 = 4373,
        [PointInfo(Device.F, "4374")]
        F374 = 4374,
        [PointInfo(Device.F, "4375")]
        F375 = 4375,
        [PointInfo(Device.F, "4376")]
        F376 = 4376,
        [PointInfo(Device.F, "4377")]
        F377 = 4377,
        [PointInfo(Device.F, "4378")]
        F378 = 4378,
        [PointInfo(Device.F, "4379")]
        F379 = 4379,
        [PointInfo(Device.F, "4380")]
        F380 = 4380,
        [PointInfo(Device.F, "4381")]
        F381 = 4381,
        [PointInfo(Device.F, "4382")]
        F382 = 4382,
        [PointInfo(Device.F, "4383")]
        F383 = 4383,
        [PointInfo(Device.F, "4384")]
        F384 = 4384,
        [PointInfo(Device.F, "4385")]
        F385 = 4385,
        [PointInfo(Device.F, "4386")]
        F386 = 4386,
        [PointInfo(Device.F, "4387")]
        F387 = 4387,
        [PointInfo(Device.F, "4388")]
        F388 = 4388,
        [PointInfo(Device.F, "4389")]
        F389 = 4389,
        [PointInfo(Device.F, "4390")]
        F390 = 4390,
        [PointInfo(Device.F, "4391")]
        F391 = 4391,
        [PointInfo(Device.F, "4392")]
        F392 = 4392,
        [PointInfo(Device.F, "4393")]
        F393 = 4393,
        [PointInfo(Device.F, "4394")]
        F394 = 4394,
        [PointInfo(Device.F, "4395")]
        F395 = 4395,
        [PointInfo(Device.F, "4396")]
        F396 = 4396,
        [PointInfo(Device.F, "4397")]
        F397 = 4397,
        [PointInfo(Device.F, "4398")]
        F398 = 4398,
        [PointInfo(Device.F, "4399")]
        F399 = 4399,
        [PointInfo(Device.F, "4400")]
        F400 = 4400,
        [PointInfo(Device.F, "4401")]
        F401 = 4401,
        [PointInfo(Device.F, "4402")]
        F402 = 4402,
        [PointInfo(Device.F, "4403")]
        F403 = 4403,
        [PointInfo(Device.F, "4404")]
        F404 = 4404,
        [PointInfo(Device.F, "4405")]
        F405 = 4405,
        [PointInfo(Device.F, "4406")]
        F406 = 4406,
        [PointInfo(Device.F, "4407")]
        F407 = 4407,
        [PointInfo(Device.F, "4408")]
        F408 = 4408,
        [PointInfo(Device.F, "4409")]
        F409 = 4409,
        [PointInfo(Device.F, "4410")]
        F410 = 4410,
        [PointInfo(Device.F, "4411")]
        F411 = 4411,
        [PointInfo(Device.F, "4412")]
        F412 = 4412,
        [PointInfo(Device.F, "4413")]
        F413 = 4413,
        [PointInfo(Device.F, "4414")]
        F414 = 4414,
        [PointInfo(Device.F, "4415")]
        F415 = 4415,
        [PointInfo(Device.F, "4416")]
        F416 = 4416,
        [PointInfo(Device.F, "4417")]
        F417 = 4417,
        [PointInfo(Device.F, "4418")]
        F418 = 4418,
        [PointInfo(Device.F, "4419")]
        F419 = 4419,
        [PointInfo(Device.F, "4420")]
        F420 = 4420,
        [PointInfo(Device.F, "4421")]
        F421 = 4421,
        [PointInfo(Device.F, "4422")]
        F422 = 4422,
        [PointInfo(Device.F, "4423")]
        F423 = 4423,
        [PointInfo(Device.F, "4424")]
        F424 = 4424,
        [PointInfo(Device.F, "4425")]
        F425 = 4425,
        [PointInfo(Device.F, "4426")]
        F426 = 4426,
        [PointInfo(Device.F, "4427")]
        F427 = 4427,
        [PointInfo(Device.F, "4428")]
        F428 = 4428,
        [PointInfo(Device.F, "4429")]
        F429 = 4429,
        [PointInfo(Device.F, "4430")]
        F430 = 4430,
        [PointInfo(Device.F, "4431")]
        F431 = 4431,
        [PointInfo(Device.F, "4432")]
        F432 = 4432,
        [PointInfo(Device.F, "4433")]
        F433 = 4433,
        [PointInfo(Device.F, "4434")]
        F434 = 4434,
        [PointInfo(Device.F, "4435")]
        F435 = 4435,
        [PointInfo(Device.F, "4436")]
        F436 = 4436,
        [PointInfo(Device.F, "4437")]
        F437 = 4437,
        [PointInfo(Device.F, "4438")]
        F438 = 4438,
        [PointInfo(Device.F, "4439")]
        F439 = 4439,
        [PointInfo(Device.F, "4440")]
        F440 = 4440,
        [PointInfo(Device.F, "4441")]
        F441 = 4441,
        [PointInfo(Device.F, "4442")]
        F442 = 4442,
        [PointInfo(Device.F, "4443")]
        F443 = 4443,
        [PointInfo(Device.F, "4444")]
        F444 = 4444,
        [PointInfo(Device.F, "4445")]
        F445 = 4445,
        [PointInfo(Device.F, "4446")]
        F446 = 4446,
        [PointInfo(Device.F, "4447")]
        F447 = 4447,
        [PointInfo(Device.F, "4448")]
        F448 = 4448,
        [PointInfo(Device.F, "4449")]
        F449 = 4449,
        [PointInfo(Device.F, "4450")]
        F450 = 4450,
        [PointInfo(Device.F, "4451")]
        F451 = 4451,
        [PointInfo(Device.F, "4452")]
        F452 = 4452,
        [PointInfo(Device.F, "4453")]
        F453 = 4453,
        [PointInfo(Device.F, "4454")]
        F454 = 4454,
        [PointInfo(Device.F, "4455")]
        F455 = 4455,
        [PointInfo(Device.F, "4456")]
        F456 = 4456,
        [PointInfo(Device.F, "4457")]
        F457 = 4457,
        [PointInfo(Device.F, "4458")]
        F458 = 4458,
        [PointInfo(Device.F, "4459")]
        F459 = 4459,
        [PointInfo(Device.F, "4460")]
        F460 = 4460,
        [PointInfo(Device.F, "4461")]
        F461 = 4461,
        [PointInfo(Device.F, "4462")]
        F462 = 4462,
        [PointInfo(Device.F, "4463")]
        F463 = 4463,
        [PointInfo(Device.F, "4464")]
        F464 = 4464,
        [PointInfo(Device.F, "4465")]
        F465 = 4465,
        [PointInfo(Device.F, "4466")]
        F466 = 4466,
        [PointInfo(Device.F, "4467")]
        F467 = 4467,
        [PointInfo(Device.F, "4468")]
        F468 = 4468,
        [PointInfo(Device.F, "4469")]
        F469 = 4469,
        [PointInfo(Device.F, "4470")]
        F470 = 4470,
        [PointInfo(Device.F, "4471")]
        F471 = 4471,
        [PointInfo(Device.F, "4472")]
        F472 = 4472,
        [PointInfo(Device.F, "4473")]
        F473 = 4473,
        [PointInfo(Device.F, "4474")]
        F474 = 4474,
        [PointInfo(Device.F, "4475")]
        F475 = 4475,
        [PointInfo(Device.F, "4476")]
        F476 = 4476,
        [PointInfo(Device.F, "4477")]
        F477 = 4477,
        [PointInfo(Device.F, "4478")]
        F478 = 4478,
        [PointInfo(Device.F, "4479")]
        F479 = 4479,
        [PointInfo(Device.F, "4480")]
        F480 = 4480,
        [PointInfo(Device.F, "4481")]
        F481 = 4481,
        [PointInfo(Device.F, "4482")]
        F482 = 4482,
        [PointInfo(Device.F, "4483")]
        F483 = 4483,
        [PointInfo(Device.F, "4484")]
        F484 = 4484,
        [PointInfo(Device.F, "4485")]
        F485 = 4485,
        [PointInfo(Device.F, "4486")]
        F486 = 4486,
        [PointInfo(Device.F, "4487")]
        F487 = 4487,
        [PointInfo(Device.F, "4488")]
        F488 = 4488,
        [PointInfo(Device.F, "4489")]
        F489 = 4489,
        [PointInfo(Device.F, "4490")]
        F490 = 4490,
        [PointInfo(Device.F, "4491")]
        F491 = 4491,
        [PointInfo(Device.F, "4492")]
        F492 = 4492,
        [PointInfo(Device.F, "4493")]
        F493 = 4493,
        [PointInfo(Device.F, "4494")]
        F494 = 4494,
        [PointInfo(Device.F, "4495")]
        F495 = 4495,
        [PointInfo(Device.F, "4496")]
        F496 = 4496,
        [PointInfo(Device.F, "4497")]
        F497 = 4497,
        [PointInfo(Device.F, "4498")]
        F498 = 4498,
        [PointInfo(Device.F, "4499")]
        F499 = 4499,
        [PointInfo(Device.F, "4500")]
        F500 = 4500,
        [PointInfo(Device.F, "4501")]
        F501 = 4501,
        [PointInfo(Device.F, "4502")]
        F502 = 4502,
        [PointInfo(Device.F, "4503")]
        F503 = 4503,
        [PointInfo(Device.F, "4504")]
        F504 = 4504,
        [PointInfo(Device.F, "4505")]
        F505 = 4505,
        [PointInfo(Device.F, "4506")]
        F506 = 4506,
        [PointInfo(Device.F, "4507")]
        F507 = 4507,
        [PointInfo(Device.F, "4508")]
        F508 = 4508,
        [PointInfo(Device.F, "4509")]
        F509 = 4509,
        [PointInfo(Device.F, "4510")]
        F510 = 4510,
        [PointInfo(Device.F, "4511")]
        F511 = 4511,
        [PointInfo(Device.F, "4512")]
        F512 = 4512,
        [PointInfo(Device.F, "4513")]
        F513 = 4513,
        [PointInfo(Device.F, "4514")]
        F514 = 4514,
        [PointInfo(Device.F, "4515")]
        F515 = 4515,
        [PointInfo(Device.F, "4516")]
        F516 = 4516,
        [PointInfo(Device.F, "4517")]
        F517 = 4517,
        [PointInfo(Device.F, "4518")]
        F518 = 4518,
        [PointInfo(Device.F, "4519")]
        F519 = 4519,
        [PointInfo(Device.F, "4520")]
        F520 = 4520,
        [PointInfo(Device.F, "4521")]
        F521 = 4521,
        [PointInfo(Device.F, "4522")]
        F522 = 4522,
        [PointInfo(Device.F, "4523")]
        F523 = 4523,
        [PointInfo(Device.F, "4524")]
        F524 = 4524,
        [PointInfo(Device.F, "4525")]
        F525 = 4525,
        [PointInfo(Device.F, "4526")]
        F526 = 4526,
        [PointInfo(Device.F, "4527")]
        F527 = 4527,
        [PointInfo(Device.F, "4528")]
        F528 = 4528,
        [PointInfo(Device.F, "4529")]
        F529 = 4529,
        [PointInfo(Device.F, "4530")]
        F530 = 4530,
        [PointInfo(Device.F, "4531")]
        F531 = 4531,
        [PointInfo(Device.F, "4532")]
        F532 = 4532,
        [PointInfo(Device.F, "4533")]
        F533 = 4533,
        [PointInfo(Device.F, "4534")]
        F534 = 4534,
        [PointInfo(Device.F, "4535")]
        F535 = 4535,
        [PointInfo(Device.F, "4536")]
        F536 = 4536,
        [PointInfo(Device.F, "4537")]
        F537 = 4537,
        [PointInfo(Device.F, "4538")]
        F538 = 4538,
        [PointInfo(Device.F, "4539")]
        F539 = 4539,
        [PointInfo(Device.F, "4540")]
        F540 = 4540,
        [PointInfo(Device.F, "4541")]
        F541 = 4541,
        [PointInfo(Device.F, "4542")]
        F542 = 4542,
        [PointInfo(Device.F, "4543")]
        F543 = 4543,
        [PointInfo(Device.F, "4544")]
        F544 = 4544,
        [PointInfo(Device.F, "4545")]
        F545 = 4545,
        [PointInfo(Device.F, "4546")]
        F546 = 4546,
        [PointInfo(Device.F, "4547")]
        F547 = 4547,
        [PointInfo(Device.F, "4548")]
        F548 = 4548,
        [PointInfo(Device.F, "4549")]
        F549 = 4549,
        [PointInfo(Device.F, "4550")]
        F550 = 4550,
        [PointInfo(Device.F, "4551")]
        F551 = 4551,
        [PointInfo(Device.F, "4552")]
        F552 = 4552,
        [PointInfo(Device.F, "4553")]
        F553 = 4553,
        [PointInfo(Device.F, "4554")]
        F554 = 4554,
        [PointInfo(Device.F, "4555")]
        F555 = 4555,
        [PointInfo(Device.F, "4556")]
        F556 = 4556,
        [PointInfo(Device.F, "4557")]
        F557 = 4557,
        [PointInfo(Device.F, "4558")]
        F558 = 4558,
        [PointInfo(Device.F, "4559")]
        F559 = 4559,
        [PointInfo(Device.F, "4560")]
        F560 = 4560,
        [PointInfo(Device.F, "4561")]
        F561 = 4561,
        [PointInfo(Device.F, "4562")]
        F562 = 4562,
        [PointInfo(Device.F, "4563")]
        F563 = 4563,
        [PointInfo(Device.F, "4564")]
        F564 = 4564,
        [PointInfo(Device.F, "4565")]
        F565 = 4565,
        [PointInfo(Device.F, "4566")]
        F566 = 4566,
        [PointInfo(Device.F, "4567")]
        F567 = 4567,
        [PointInfo(Device.F, "4568")]
        F568 = 4568,
        [PointInfo(Device.F, "4569")]
        F569 = 4569,
        [PointInfo(Device.F, "4570")]
        F570 = 4570,
        [PointInfo(Device.F, "4571")]
        F571 = 4571,
        [PointInfo(Device.F, "4572")]
        F572 = 4572,
        [PointInfo(Device.F, "4573")]
        F573 = 4573,
        [PointInfo(Device.F, "4574")]
        F574 = 4574,
        [PointInfo(Device.F, "4575")]
        F575 = 4575,
        [PointInfo(Device.F, "4576")]
        F576 = 4576,
        [PointInfo(Device.F, "4577")]
        F577 = 4577,
        [PointInfo(Device.F, "4578")]
        F578 = 4578,
        [PointInfo(Device.F, "4579")]
        F579 = 4579,
        [PointInfo(Device.F, "4580")]
        F580 = 4580,
        [PointInfo(Device.F, "4581")]
        F581 = 4581,
        [PointInfo(Device.F, "4582")]
        F582 = 4582,
        [PointInfo(Device.F, "4583")]
        F583 = 4583,
        [PointInfo(Device.F, "4584")]
        F584 = 4584,
        [PointInfo(Device.F, "4585")]
        F585 = 4585,
        [PointInfo(Device.F, "4586")]
        F586 = 4586,
        [PointInfo(Device.F, "4587")]
        F587 = 4587,
        [PointInfo(Device.F, "4588")]
        F588 = 4588,
        [PointInfo(Device.F, "4589")]
        F589 = 4589,
        [PointInfo(Device.F, "4590")]
        F590 = 4590,
        [PointInfo(Device.F, "4591")]
        F591 = 4591,
        [PointInfo(Device.F, "4592")]
        F592 = 4592,
        [PointInfo(Device.F, "4593")]
        F593 = 4593,
        [PointInfo(Device.F, "4594")]
        F594 = 4594,
        [PointInfo(Device.F, "4595")]
        F595 = 4595,
        [PointInfo(Device.F, "4596")]
        F596 = 4596,
        [PointInfo(Device.F, "4597")]
        F597 = 4597,
        [PointInfo(Device.F, "4598")]
        F598 = 4598,
        [PointInfo(Device.F, "4599")]
        F599 = 4599,
        [PointInfo(Device.F, "4600")]
        F600 = 4600,
        [PointInfo(Device.F, "4601")]
        F601 = 4601,
        [PointInfo(Device.F, "4602")]
        F602 = 4602,
        [PointInfo(Device.F, "4603")]
        F603 = 4603,
        [PointInfo(Device.F, "4604")]
        F604 = 4604,
        [PointInfo(Device.F, "4605")]
        F605 = 4605,
        [PointInfo(Device.F, "4606")]
        F606 = 4606,
        [PointInfo(Device.F, "4607")]
        F607 = 4607,
        [PointInfo(Device.F, "4608")]
        F608 = 4608,
        [PointInfo(Device.F, "4609")]
        F609 = 4609,
        [PointInfo(Device.F, "4610")]
        F610 = 4610,
        [PointInfo(Device.F, "4611")]
        F611 = 4611,
        [PointInfo(Device.F, "4612")]
        F612 = 4612,
        [PointInfo(Device.F, "4613")]
        F613 = 4613,
        [PointInfo(Device.F, "4614")]
        F614 = 4614,
        [PointInfo(Device.F, "4615")]
        F615 = 4615,
        [PointInfo(Device.F, "4616")]
        F616 = 4616,
        [PointInfo(Device.F, "4617")]
        F617 = 4617,
        [PointInfo(Device.F, "4618")]
        F618 = 4618,
        [PointInfo(Device.F, "4619")]
        F619 = 4619,
        [PointInfo(Device.F, "4620")]
        F620 = 4620,
        [PointInfo(Device.F, "4621")]
        F621 = 4621,
        [PointInfo(Device.F, "4622")]
        F622 = 4622,
        [PointInfo(Device.F, "4623")]
        F623 = 4623,
        [PointInfo(Device.F, "4624")]
        F624 = 4624,
        [PointInfo(Device.F, "4625")]
        F625 = 4625,
        [PointInfo(Device.F, "4626")]
        F626 = 4626,
        [PointInfo(Device.F, "4627")]
        F627 = 4627,
        [PointInfo(Device.F, "4628")]
        F628 = 4628,
        [PointInfo(Device.F, "4629")]
        F629 = 4629,
        [PointInfo(Device.F, "4630")]
        F630 = 4630,
        [PointInfo(Device.F, "4631")]
        F631 = 4631,
        [PointInfo(Device.F, "4632")]
        F632 = 4632,
        [PointInfo(Device.F, "4633")]
        F633 = 4633,
        [PointInfo(Device.F, "4634")]
        F634 = 4634,
        [PointInfo(Device.F, "4635")]
        F635 = 4635,
        [PointInfo(Device.F, "4636")]
        F636 = 4636,
        [PointInfo(Device.F, "4637")]
        F637 = 4637,
        [PointInfo(Device.F, "4638")]
        F638 = 4638,
        [PointInfo(Device.F, "4639")]
        F639 = 4639,
        [PointInfo(Device.F, "4640")]
        F640 = 4640,
        [PointInfo(Device.F, "4641")]
        F641 = 4641,
        [PointInfo(Device.F, "4642")]
        F642 = 4642,
        [PointInfo(Device.F, "4643")]
        F643 = 4643,
        [PointInfo(Device.F, "4644")]
        F644 = 4644,
        [PointInfo(Device.F, "4645")]
        F645 = 4645,
        [PointInfo(Device.F, "4646")]
        F646 = 4646,
        [PointInfo(Device.F, "4647")]
        F647 = 4647,
        [PointInfo(Device.F, "4648")]
        F648 = 4648,
        [PointInfo(Device.F, "4649")]
        F649 = 4649,
        [PointInfo(Device.F, "4650")]
        F650 = 4650,
        [PointInfo(Device.F, "4651")]
        F651 = 4651,
        [PointInfo(Device.F, "4652")]
        F652 = 4652,
        [PointInfo(Device.F, "4653")]
        F653 = 4653,
        [PointInfo(Device.F, "4654")]
        F654 = 4654,
        [PointInfo(Device.F, "4655")]
        F655 = 4655,
        [PointInfo(Device.F, "4656")]
        F656 = 4656,
        [PointInfo(Device.F, "4657")]
        F657 = 4657,
        [PointInfo(Device.F, "4658")]
        F658 = 4658,
        [PointInfo(Device.F, "4659")]
        F659 = 4659,
        [PointInfo(Device.F, "4660")]
        F660 = 4660,
        [PointInfo(Device.F, "4661")]
        F661 = 4661,
        [PointInfo(Device.F, "4662")]
        F662 = 4662,
        [PointInfo(Device.F, "4663")]
        F663 = 4663,
        [PointInfo(Device.F, "4664")]
        F664 = 4664,
        [PointInfo(Device.F, "4665")]
        F665 = 4665,
        [PointInfo(Device.F, "4666")]
        F666 = 4666,
        [PointInfo(Device.F, "4667")]
        F667 = 4667,
        [PointInfo(Device.F, "4668")]
        F668 = 4668,
        [PointInfo(Device.F, "4669")]
        F669 = 4669,
        [PointInfo(Device.F, "4670")]
        F670 = 4670,
        [PointInfo(Device.F, "4671")]
        F671 = 4671,
        [PointInfo(Device.F, "4672")]
        F672 = 4672,
        [PointInfo(Device.F, "4673")]
        F673 = 4673,
        [PointInfo(Device.F, "4674")]
        F674 = 4674,
        [PointInfo(Device.F, "4675")]
        F675 = 4675,
        [PointInfo(Device.F, "4676")]
        F676 = 4676,
        [PointInfo(Device.F, "4677")]
        F677 = 4677,
        [PointInfo(Device.F, "4678")]
        F678 = 4678,
        [PointInfo(Device.F, "4679")]
        F679 = 4679,
        [PointInfo(Device.F, "4680")]
        F680 = 4680,
        [PointInfo(Device.F, "4681")]
        F681 = 4681,
        [PointInfo(Device.F, "4682")]
        F682 = 4682,
        [PointInfo(Device.F, "4683")]
        F683 = 4683,
        [PointInfo(Device.F, "4684")]
        F684 = 4684,
        [PointInfo(Device.F, "4685")]
        F685 = 4685,
        [PointInfo(Device.F, "4686")]
        F686 = 4686,
        [PointInfo(Device.F, "4687")]
        F687 = 4687,
        [PointInfo(Device.F, "4688")]
        F688 = 4688,
        [PointInfo(Device.F, "4689")]
        F689 = 4689,
        [PointInfo(Device.F, "4690")]
        F690 = 4690,
        [PointInfo(Device.F, "4691")]
        F691 = 4691,
        [PointInfo(Device.F, "4692")]
        F692 = 4692,
        [PointInfo(Device.F, "4693")]
        F693 = 4693,
        [PointInfo(Device.F, "4694")]
        F694 = 4694,
        [PointInfo(Device.F, "4695")]
        F695 = 4695,
        [PointInfo(Device.F, "4696")]
        F696 = 4696,
        [PointInfo(Device.F, "4697")]
        F697 = 4697,
        [PointInfo(Device.F, "4698")]
        F698 = 4698,
        [PointInfo(Device.F, "4699")]
        F699 = 4699,
        [PointInfo(Device.F, "4700")]
        F700 = 4700,
        [PointInfo(Device.F, "4701")]
        F701 = 4701,
        [PointInfo(Device.F, "4702")]
        F702 = 4702,
        [PointInfo(Device.F, "4703")]
        F703 = 4703,
        [PointInfo(Device.F, "4704")]
        F704 = 4704,
        [PointInfo(Device.F, "4705")]
        F705 = 4705,
        [PointInfo(Device.F, "4706")]
        F706 = 4706,
        [PointInfo(Device.F, "4707")]
        F707 = 4707,
        [PointInfo(Device.F, "4708")]
        F708 = 4708,
        [PointInfo(Device.F, "4709")]
        F709 = 4709,
        [PointInfo(Device.F, "4710")]
        F710 = 4710,
        [PointInfo(Device.F, "4711")]
        F711 = 4711,
        [PointInfo(Device.F, "4712")]
        F712 = 4712,
        [PointInfo(Device.F, "4713")]
        F713 = 4713,
        [PointInfo(Device.F, "4714")]
        F714 = 4714,
        [PointInfo(Device.F, "4715")]
        F715 = 4715,
        [PointInfo(Device.F, "4716")]
        F716 = 4716,
        [PointInfo(Device.F, "4717")]
        F717 = 4717,
        [PointInfo(Device.F, "4718")]
        F718 = 4718,
        [PointInfo(Device.F, "4719")]
        F719 = 4719,
        [PointInfo(Device.F, "4720")]
        F720 = 4720,
        [PointInfo(Device.F, "4721")]
        F721 = 4721,
        [PointInfo(Device.F, "4722")]
        F722 = 4722,
        [PointInfo(Device.F, "4723")]
        F723 = 4723,
        [PointInfo(Device.F, "4724")]
        F724 = 4724,
        [PointInfo(Device.F, "4725")]
        F725 = 4725,
        [PointInfo(Device.F, "4726")]
        F726 = 4726,
        [PointInfo(Device.F, "4727")]
        F727 = 4727,
        [PointInfo(Device.F, "4728")]
        F728 = 4728,
        [PointInfo(Device.F, "4729")]
        F729 = 4729,
        [PointInfo(Device.F, "4730")]
        F730 = 4730,
        [PointInfo(Device.F, "4731")]
        F731 = 4731,
        [PointInfo(Device.F, "4732")]
        F732 = 4732,
        [PointInfo(Device.F, "4733")]
        F733 = 4733,
        [PointInfo(Device.F, "4734")]
        F734 = 4734,
        [PointInfo(Device.F, "4735")]
        F735 = 4735,
        [PointInfo(Device.F, "4736")]
        F736 = 4736,
        [PointInfo(Device.F, "4737")]
        F737 = 4737,
        [PointInfo(Device.F, "4738")]
        F738 = 4738,
        [PointInfo(Device.F, "4739")]
        F739 = 4739,
        [PointInfo(Device.F, "4740")]
        F740 = 4740,
        [PointInfo(Device.F, "4741")]
        F741 = 4741,
        [PointInfo(Device.F, "4742")]
        F742 = 4742,
        [PointInfo(Device.F, "4743")]
        F743 = 4743,
        [PointInfo(Device.F, "4744")]
        F744 = 4744,
        [PointInfo(Device.F, "4745")]
        F745 = 4745,
        [PointInfo(Device.F, "4746")]
        F746 = 4746,
        [PointInfo(Device.F, "4747")]
        F747 = 4747,
        [PointInfo(Device.F, "4748")]
        F748 = 4748,
        [PointInfo(Device.F, "4749")]
        F749 = 4749,
        [PointInfo(Device.F, "4750")]
        F750 = 4750,
        [PointInfo(Device.F, "4751")]
        F751 = 4751,
        [PointInfo(Device.F, "4752")]
        F752 = 4752,
        [PointInfo(Device.F, "4753")]
        F753 = 4753,
        [PointInfo(Device.F, "4754")]
        F754 = 4754,
        [PointInfo(Device.F, "4755")]
        F755 = 4755,
        [PointInfo(Device.F, "4756")]
        F756 = 4756,
        [PointInfo(Device.F, "4757")]
        F757 = 4757,
        [PointInfo(Device.F, "4758")]
        F758 = 4758,
        [PointInfo(Device.F, "4759")]
        F759 = 4759,
        [PointInfo(Device.F, "4760")]
        F760 = 4760,
        [PointInfo(Device.F, "4761")]
        F761 = 4761,
        [PointInfo(Device.F, "4762")]
        F762 = 4762,
        [PointInfo(Device.F, "4763")]
        F763 = 4763,
        [PointInfo(Device.F, "4764")]
        F764 = 4764,
        [PointInfo(Device.F, "4765")]
        F765 = 4765,
        [PointInfo(Device.F, "4766")]
        F766 = 4766,
        [PointInfo(Device.F, "4767")]
        F767 = 4767,
        [PointInfo(Device.F, "4768")]
        F768 = 4768,
        [PointInfo(Device.F, "4769")]
        F769 = 4769,
        [PointInfo(Device.F, "4770")]
        F770 = 4770,
        [PointInfo(Device.F, "4771")]
        F771 = 4771,
        [PointInfo(Device.F, "4772")]
        F772 = 4772,
        [PointInfo(Device.F, "4773")]
        F773 = 4773,
        [PointInfo(Device.F, "4774")]
        F774 = 4774,
        [PointInfo(Device.F, "4775")]
        F775 = 4775,
        [PointInfo(Device.F, "4776")]
        F776 = 4776,
        [PointInfo(Device.F, "4777")]
        F777 = 4777,
        [PointInfo(Device.F, "4778")]
        F778 = 4778,
        [PointInfo(Device.F, "4779")]
        F779 = 4779,
        [PointInfo(Device.F, "4780")]
        F780 = 4780,
        [PointInfo(Device.F, "4781")]
        F781 = 4781,
        [PointInfo(Device.F, "4782")]
        F782 = 4782,
        [PointInfo(Device.F, "4783")]
        F783 = 4783,
        [PointInfo(Device.F, "4784")]
        F784 = 4784,
        [PointInfo(Device.F, "4785")]
        F785 = 4785,
        [PointInfo(Device.F, "4786")]
        F786 = 4786,
        [PointInfo(Device.F, "4787")]
        F787 = 4787,
        [PointInfo(Device.F, "4788")]
        F788 = 4788,
        [PointInfo(Device.F, "4789")]
        F789 = 4789,
        [PointInfo(Device.F, "4790")]
        F790 = 4790,
        [PointInfo(Device.F, "4791")]
        F791 = 4791,
        [PointInfo(Device.F, "4792")]
        F792 = 4792,
        [PointInfo(Device.F, "4793")]
        F793 = 4793,
        [PointInfo(Device.F, "4794")]
        F794 = 4794,
        [PointInfo(Device.F, "4795")]
        F795 = 4795,
        [PointInfo(Device.F, "4796")]
        F796 = 4796,
        [PointInfo(Device.F, "4797")]
        F797 = 4797,
        [PointInfo(Device.F, "4798")]
        F798 = 4798,
        [PointInfo(Device.F, "4799")]
        F799 = 4799,
        //[PointInfo(Device.F, "4800")]
        //F800 = 4800,
        //[PointInfo(Device.F, "4801")]
        //F801 = 4801,
        //[PointInfo(Device.F, "4802")]
        //F802 = 4802,
        //[PointInfo(Device.F, "4803")]
        //F803 = 4803,
        //[PointInfo(Device.F, "4804")]
        //F804 = 4804,
        //[PointInfo(Device.F, "4805")]
        //F805 = 4805,
        //[PointInfo(Device.F, "4806")]
        //F806 = 4806,
        //[PointInfo(Device.F, "4807")]
        //F807 = 4807,
        //[PointInfo(Device.F, "4808")]
        //F808 = 4808,
        //[PointInfo(Device.F, "4809")]
        //F809 = 4809,
        //[PointInfo(Device.F, "4810")]
        //F810 = 4810,
        //[PointInfo(Device.F, "4811")]
        //F811 = 4811,
        //[PointInfo(Device.F, "4812")]
        //F812 = 4812,
        //[PointInfo(Device.F, "4813")]
        //F813 = 4813,
        //[PointInfo(Device.F, "4814")]
        //F814 = 4814,
        //[PointInfo(Device.F, "4815")]
        //F815 = 4815,
        //[PointInfo(Device.F, "4816")]
        //F816 = 4816,
        //[PointInfo(Device.F, "4817")]
        //F817 = 4817,
        //[PointInfo(Device.F, "4818")]
        //F818 = 4818,
        //[PointInfo(Device.F, "4819")]
        //F819 = 4819,
        //[PointInfo(Device.F, "4820")]
        //F820 = 4820,
        //[PointInfo(Device.F, "4821")]
        //F821 = 4821,
        //[PointInfo(Device.F, "4822")]
        //F822 = 4822,
        //[PointInfo(Device.F, "4823")]
        //F823 = 4823,
        //[PointInfo(Device.F, "4824")]
        //F824 = 4824,
        //[PointInfo(Device.F, "4825")]
        //F825 = 4825,
        //[PointInfo(Device.F, "4826")]
        //F826 = 4826,
        //[PointInfo(Device.F, "4827")]
        //F827 = 4827,
        //[PointInfo(Device.F, "4828")]
        //F828 = 4828,
        //[PointInfo(Device.F, "4829")]
        //F829 = 4829,
        //[PointInfo(Device.F, "4830")]
        //F830 = 4830,
        //[PointInfo(Device.F, "4831")]
        //F831 = 4831,
        //[PointInfo(Device.F, "4832")]
        //F832 = 4832,
        //[PointInfo(Device.F, "4833")]
        //F833 = 4833,
        //[PointInfo(Device.F, "4834")]
        //F834 = 4834,
        //[PointInfo(Device.F, "4835")]
        //F835 = 4835,
        //[PointInfo(Device.F, "4836")]
        //F836 = 4836,
        //[PointInfo(Device.F, "4837")]
        //F837 = 4837,
        //[PointInfo(Device.F, "4838")]
        //F838 = 4838,
        //[PointInfo(Device.F, "4839")]
        //F839 = 4839,
        //[PointInfo(Device.F, "4840")]
        //F840 = 4840,
        //[PointInfo(Device.F, "4841")]
        //F841 = 4841,
        //[PointInfo(Device.F, "4842")]
        //F842 = 4842,
        //[PointInfo(Device.F, "4843")]
        //F843 = 4843,
        //[PointInfo(Device.F, "4844")]
        //F844 = 4844,
        //[PointInfo(Device.F, "4845")]
        //F845 = 4845,
        //[PointInfo(Device.F, "4846")]
        //F846 = 4846,
        //[PointInfo(Device.F, "4847")]
        //F847 = 4847,
        //[PointInfo(Device.F, "4848")]
        //F848 = 4848,
        //[PointInfo(Device.F, "4849")]
        //F849 = 4849,
        //[PointInfo(Device.F, "4850")]
        //F850 = 4850,
        //[PointInfo(Device.F, "4851")]
        //F851 = 4851,
        //[PointInfo(Device.F, "4852")]
        //F852 = 4852,
        //[PointInfo(Device.F, "4853")]
        //F853 = 4853,
        //[PointInfo(Device.F, "4854")]
        //F854 = 4854,
        //[PointInfo(Device.F, "4855")]
        //F855 = 4855,
        //[PointInfo(Device.F, "4856")]
        //F856 = 4856,
        //[PointInfo(Device.F, "4857")]
        //F857 = 4857,
        //[PointInfo(Device.F, "4858")]
        //F858 = 4858,
        //[PointInfo(Device.F, "4859")]
        //F859 = 4859,
        //[PointInfo(Device.F, "4860")]
        //F860 = 4860,
        //[PointInfo(Device.F, "4861")]
        //F861 = 4861,
        //[PointInfo(Device.F, "4862")]
        //F862 = 4862,
        //[PointInfo(Device.F, "4863")]
        //F863 = 4863,
        //[PointInfo(Device.F, "4864")]
        //F864 = 4864,
        //[PointInfo(Device.F, "4865")]
        //F865 = 4865,
        //[PointInfo(Device.F, "4866")]
        //F866 = 4866,
        //[PointInfo(Device.F, "4867")]
        //F867 = 4867,
        //[PointInfo(Device.F, "4868")]
        //F868 = 4868,
        //[PointInfo(Device.F, "4869")]
        //F869 = 4869,
        //[PointInfo(Device.F, "4870")]
        //F870 = 4870,
        //[PointInfo(Device.F, "4871")]
        //F871 = 4871,
        //[PointInfo(Device.F, "4872")]
        //F872 = 4872,
        //[PointInfo(Device.F, "4873")]
        //F873 = 4873,
        //[PointInfo(Device.F, "4874")]
        //F874 = 4874,
        //[PointInfo(Device.F, "4875")]
        //F875 = 4875,
        //[PointInfo(Device.F, "4876")]
        //F876 = 4876,
        //[PointInfo(Device.F, "4877")]
        //F877 = 4877,
        //[PointInfo(Device.F, "4878")]
        //F878 = 4878,
        //[PointInfo(Device.F, "4879")]
        //F879 = 4879,
        //[PointInfo(Device.F, "4880")]
        //F880 = 4880,
        //[PointInfo(Device.F, "4881")]
        //F881 = 4881,
        //[PointInfo(Device.F, "4882")]
        //F882 = 4882,
        //[PointInfo(Device.F, "4883")]
        //F883 = 4883,
        //[PointInfo(Device.F, "4884")]
        //F884 = 4884,
        //[PointInfo(Device.F, "4885")]
        //F885 = 4885,
        //[PointInfo(Device.F, "4886")]
        //F886 = 4886,
        //[PointInfo(Device.F, "4887")]
        //F887 = 4887,
        //[PointInfo(Device.F, "4888")]
        //F888 = 4888,
        //[PointInfo(Device.F, "4889")]
        //F889 = 4889,
        //[PointInfo(Device.F, "4890")]
        //F890 = 4890,
        //[PointInfo(Device.F, "4891")]
        //F891 = 4891,
        //[PointInfo(Device.F, "4892")]
        //F892 = 4892,
        //[PointInfo(Device.F, "4893")]
        //F893 = 4893,
        //[PointInfo(Device.F, "4894")]
        //F894 = 4894,
        //[PointInfo(Device.F, "4895")]
        //F895 = 4895,
        //[PointInfo(Device.F, "4896")]
        //F896 = 4896,
        //[PointInfo(Device.F, "4897")]
        //F897 = 4897,
        //[PointInfo(Device.F, "4898")]
        //F898 = 4898,
        //[PointInfo(Device.F, "4899")]
        //F899 = 4899,
        [PointInfo(Device.D, "軸1軸錯誤編號")]
        D3104 = 43104,
        [PointInfo(Device.D, "軸1軸警報編號")]
        D3105 = 43105,
        [PointInfo(Device.D, "軸2軸錯誤編號")]
        D3204 = 43204,
        [PointInfo(Device.D, "軸2軸警報編號")]
        D3205 = 43205,
        [PointInfo(Device.D, "軸3軸錯誤編號")]
        D3304 = 43304,
        [PointInfo(Device.D, "軸3軸警報編號")]
        D3305 = 43305,
        [PointInfo(Device.D, "軸4軸錯誤編號")]
        D3404 = 43404,
        [PointInfo(Device.D, "軸4軸警報編號")]
        D3405 = 43405,
        [PointInfo(Device.D, "軸5軸錯誤編號")]
        D3504 = 43504,
        [PointInfo(Device.D, "軸5軸警報編號")]
        D3505 = 43505,
        [PointInfo(Device.D, "軸6軸錯誤編號")]
        D3604 = 43604,
        [PointInfo(Device.D, "軸6軸警報編號")]
        D3605 = 43605,
    }
}
