using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NewsPortal.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rubrics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rubrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RubricId = table.Column<int>(type: "int", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PublishDate = table.Column<DateTime>(type: "date", nullable: false),
                    Views = table.Column<int>(type: "int", nullable: false),
                    Lead = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Rubrics_RubricId",
                        column: x => x.RubricId,
                        principalTable: "Rubrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Rubrics",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Новини громади: благоустрій, транспорт, комунальні служби.", "Місто" },
                    { 2, "Школи, коледжі, олімпіади та вступна кампанія.", "Освіта" },
                    { 3, "IT, гаджети, штучний інтелект і цифрові сервіси.", "Технології" },
                    { 4, "Змагання, результати та спортивне життя регіону.", "Спорт" },
                    { 5, "Виставки, концерти, книжки й театр.", "Культура" },
                    { 6, "Бізнес, ціни, підприємства та робочі місця.", "Економіка" },
                    { 7, "Медицина, профілактика та здоровий спосіб життя.", "Здоров'я" }
                });

            migrationBuilder.InsertData(
                table: "Articles",
                columns: new[] { "Id", "Author", "Body", "Lead", "PublishDate", "RubricId", "Title", "Views" },
                values: new object[,]
                {
                    { 1, "Олена Мартинюк", "Нову зупинку обладнали навісом, лавками та електронним табло.\nДані про рух автобусів надходять із GPS-трекерів перевізників.\nНаступного року такі табло планують встановити ще на шести зупинках.", "Електронне табло показує час прибуття автобусів у реальному часі.", new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "На центральній площі встановили нову зупинку з табло", 412 },
                    { 2, "Андрій Коваль", "Олімпіада тривала п'ять годин, учасники писали розв'язки мовою C#.\nПереможці отримали дипломи першого ступеня та запрошення на всеукраїнський етап.\nКерівник команди зазначив, що студенти тренувалися щотижня від вересня.", "Команда третього курсу розв'язала сім задач із восьми.", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Студенти коледжу перемогли в обласній олімпіаді з програмування", 958 },
                    { 3, "Ірина Литвин", "Каталог містить понад дванадцять тисяч видань.\nЧитачі можуть забронювати книжку на три дні й забрати її на абонементі.\nДля користування достатньо зареєструватися за електронною поштою.", "Тепер книжку можна знайти й забронювати з телефона.", new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Міська бібліотека запустила онлайн-каталог", 534 },
                    { 4, "Сергій Бондар", "Матч чвертьфіналу завершився з рахунком 2:1.\nПівфінал відбудеться навесні на домашньому стадіоні.\nКлуб запрошує вболівальників підтримати команду.", "Вирішальний гол забили на 87-й хвилині.", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Футбольна команда міста вийшла до півфіналу кубка області", 1320 },
                    { 5, "Наталія Гриценко", "Ремонт тривав пів року й фінансувався з обласного бюджету.\nУ відділенні одночасно можуть проходити лікування сорок пацієнтів.\nЗапис на консультацію відкрито через електронну чергу.", "Відділення отримало нові тренажери та басейн.", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "У лікарні відкрили оновлене відділення реабілітації", 687 },
                    { 6, "Віталій Руденко", "Новий цех оснащено верстатами з числовим програмним керуванням.\nПродукцію планують експортувати до Польщі та Чехії.\nКомпанія також відкрила програму стажування для випускників.", "Підприємство створило тридцять п'ять нових робочих місць.", new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "Місцевий виробник меблів відкрив новий цех", 389 },
                    { 7, "Андрій Коваль", "Не переходьте за посиланнями з невідомих повідомлень і не повідомляйте коди з SMS.\nУвімкніть двофакторну автентифікацію в месенджерах і банківських застосунках.\nОновлюйте операційну систему: оновлення закривають відомі вразливості.", "Кіберполіція назвала найпоширеніші схеми обману.", new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Як захистити смартфон від шахраїв: поради фахівців", 2140 },
                    { 8, "Олена Мартинюк", "Саджанці передало місцеве лісництво.\nКожен клас узяв опіку над кількома деревами.\nНаступна толока запланована на квітень.", "Акцію організувала екологічна громадська організація.", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Школярі висадили алею з п'ятдесяти лип", 276 },
                    { 9, "Ірина Литвин", "Більшість експонатів передали жителі навколишніх сіл.\nВиставка працюватиме до кінця лютого.\nДля шкільних груп проводять безкоштовні екскурсії.", "Експозиція налічує понад сто вишитих рушників ХІХ–ХХ століть.", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "У краєзнавчому музеї відкрилася виставка старовинних рушників", 445 },
                    { 10, "Тетяна Савчук", "Пробне тестування допоможе ознайомитися з процедурою і форматом завдань.\nУчасники отримають результати в особистому кабінеті.\nКількість місць у пунктах тестування обмежена.", "Зареєструватися можна до кінця січня.", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Розпочалася реєстрація на пробне НМТ", 1754 },
                    { 11, "Віталій Руденко", "Валідатори встановили в усіх автобусах міських маршрутів.\nГотівку прийматимуть до кінця перехідного періоду.\nПільговики користуються електронними квитками.", "Оплатити проїзд можна банківською карткою або смартфоном.", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Міські автобуси переходять на безготівкову оплату", 1102 },
                    { 12, "Сергій Бондар", "Турнір проходив за швейцарською системою в дев'ять турів.\nПереможцем став кандидат у майстри спорту з обласного центру.\nНаступного року змагання знову прийме наше місто.", "Наймолодшому учасникові вісім років.", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Чемпіонат області з шахів зібрав сто двадцять учасників", 318 },
                    { 13, "Тетяна Савчук", "Учнів навчають перевіряти відповіді й посилатися на джерела.\nПисьмові роботи частіше виконують у класі.\nБатьків закликають обговорювати з дітьми правила безпечного користування.", "Вчителі розповіли, як використовують чат-ботів на уроках.", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Штучний інтелект у школі: що змінюється для учнів", 1890 },
                    { 14, "Віталій Руденко", "Аналітики пов'язують подорожчання з сезонними чинниками.\nХліб і крупи майже не змінилися в ціні.\nНа ринку традиційно дешевше, ніж у супермаркетах.", "Найбільше зросли ціни на овочі та молочну продукцію.", new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "Ціни на продукти: що подорожчало за місяць", 964 },
                    { 15, "Наталія Гриценко", "Найкращий час для щеплення – до початку епідемічного сезону.\nВакцинація особливо важлива для людей похилого віку.\nЗаписатися можна через сімейного лікаря.", "Вакцинуватися можна в амбулаторіях сімейної медицини.", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "Лікарі нагадують про щеплення від грипу", 512 },
                    { 16, "Ірина Литвин", "Режисерка поставила класичний текст у сучасних декораціях.\nУ виставі грають студенти та вчителі.\nНаступний показ відбудеться в грудні.", "Вистава зібрала повну залу Будинку культури.", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Аматорський театр показав прем'єру за п'єсою Куліша", 233 },
                    { 17, "Андрій Коваль", "Лабораторія отримала конструктори, 3D-принтер і мікроконтролери.\nЗаняття відкриті також для старшокласників.\nПерші проєкти покажуть на весняній виставці.", "Студенти збиратимуть і програмуватимуть роботів.", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Коледж відкрив лабораторію робототехніки", 702 },
                    { 18, "Олена Мартинюк", "Збір тривав три тижні, до нього долучилися підприємці й випускники.\nОбладнання вже встановили та перевірили.\nОрганізатори опублікували звіт про витрати.", "Генератори отримали чотири школи громади.", new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Волонтери зібрали кошти на генератори для шкіл", 845 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_PublishDate",
                table: "Articles",
                column: "PublishDate");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_RubricId",
                table: "Articles",
                column: "RubricId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_Views",
                table: "Articles",
                column: "Views");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ArticleId_CreatedAt",
                table: "Comments",
                columns: new[] { "ArticleId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Rubrics_Name",
                table: "Rubrics",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Rubrics");
        }
    }
}
