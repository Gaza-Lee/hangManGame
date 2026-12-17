using hangManGame.Models;

namespace hangManGame.Data
{
    public static class WordBank
    {
        public const int CuratedLevelsPerCategory = 10;
        private const int WordsPerLevel = 3;

        public static IReadOnlyList<string> Categories { get; } = new[]
        {
            "Animals",
            "Programming",
            "Science",
            "World",
            "Everyday"
        };

        private static readonly Dictionary<string, IReadOnlyList<LevelDefinition>> CuratedLevels = BuildCuratedLevels();
        private static readonly Dictionary<string, IReadOnlyList<WordEntry>> ExtraPools = BuildExtraPools();
        private static readonly Dictionary<string, IReadOnlyList<WordEntry>> Pools = BuildPools();

        public static int GetCategoryIndex(string category)
        {
            for (int i = 0; i < Categories.Count; i++)
            {
                if (Categories[i] == category)
                {
                    return i;
                }
            }

            return -1;
        }

        public static LevelDefinition GetLevel(string category, int localNumber)
        {
            if (!CuratedLevels.TryGetValue(category, out IReadOnlyList<LevelDefinition>? curated))
            {
                throw new ArgumentException($"Unknown category: {category}", nameof(category));
            }

            if (localNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(localNumber));
            }

            if (localNumber <= curated.Count)
            {
                return curated[localNumber - 1];
            }

            return CreateGeneratedLevel(category, localNumber);
        }

        private static int LivesForLevel(int localNumber) => localNumber switch
        {
            <= 4 => 4,
            <= 7 => 3,
            <= 12 => 2,
            _ => 1
        };

        private static int HintsForLevel(int localNumber) => localNumber switch
        {
            <= 1 => 2,
            <= 6 => 1,
            _ => 0
        };

        private static LevelDefinition CreateGeneratedLevel(string category, int localNumber)
        {
            int generatedIndex = localNumber - CuratedLevelsPerCategory - 1;
            IReadOnlyList<WordEntry> extraPool = ExtraPools[category];
            int extraLevels = extraPool.Count / WordsPerLevel;

            IReadOnlyList<WordEntry> pool;
            int cycle;
            int levelInCycle;

            if (generatedIndex < extraLevels)
            {
                pool = extraPool;
                cycle = 0;
                levelInCycle = generatedIndex;
            }
            else
            {
                pool = Pools[category];
                int levelsPerCycle = pool.Count / WordsPerLevel;
                int fullIndex = generatedIndex - extraLevels;
                cycle = 1 + fullIndex / levelsPerCycle;
                levelInCycle = fullIndex % levelsPerCycle;
            }

            int[] order = BuildShuffledOrder(category, cycle, pool.Count);
            int start = levelInCycle * WordsPerLevel;

            var words = new List<WordEntry>(WordsPerLevel);
            for (int i = 0; i < WordsPerLevel; i++)
            {
                words.Add(pool[order[start + i]]);
            }

            return new LevelDefinition(
                category,
                localNumber,
                LivesForLevel(localNumber),
                HintsForLevel(localNumber),
                words);
        }

        private static int[] BuildShuffledOrder(string category, int cycle, int count)
        {
            int[] order = new int[count];
            for (int i = 0; i < count; i++)
            {
                order[i] = i;
            }

            int categoryIndex = Math.Max(0, GetCategoryIndex(category)) + 1;
            uint state = unchecked(0x9E3779B9u * (uint)categoryIndex + 0x85EBCA6Bu * (uint)(cycle + 1));
            for (int i = count - 1; i > 0; i--)
            {
                state = unchecked(state * 1664525u + 1013904223u);
                int j = (int)(state % (uint)(i + 1));
                (order[i], order[j]) = (order[j], order[i]);
            }

            return order;
        }

        private static Dictionary<string, IReadOnlyList<LevelDefinition>> BuildCuratedLevels()
        {
            var animals = new List<LevelDefinition>
            {
                CreateCurated("Animals", 1,
                    ("CAT", "A whiskered pet that purrs"),
                    ("DOG", "A loyal four-legged friend"),
                    ("FISH", "It lives and breathes underwater")),
                CreateCurated("Animals", 2,
                    ("TIGER", "A big striped cat from Asia"),
                    ("ZEBRA", "A horse with black and white stripes"),
                    ("PANDA", "A bamboo-eating bear from China")),
                CreateCurated("Animals", 3,
                    ("ELEPHANT", "The largest land animal, with a trunk"),
                    ("CHAMELEON", "A lizard that changes colour"),
                    ("KANGAROO", "A hopping marsupial from Australia")),
                CreateCurated("Animals", 4,
                    ("PARROT", "A colourful bird that can mimic speech"),
                    ("MONKEY", "A clever primate that loves climbing"),
                    ("RABBIT", "A fast hopping animal with long ears")),
                CreateCurated("Animals", 5,
                    ("CROCODILE", "A large armoured reptile with powerful jaws"),
                    ("ORANGUTAN", "A red-haired ape from the rainforest"),
                    ("CHIMPANZEE", "A highly intelligent ape that uses tools")),
                CreateCurated("Animals", 6,
                    ("LEOPARD", "A spotted big cat that climbs trees"),
                    ("DOLPHIN", "A smart marine mammal that clicks and leaps"),
                    ("PENGUIN", "A flightless bird that swims in cold seas")),
                CreateCurated("Animals", 7,
                    ("TORTOISE", "A slow land reptile with a hard shell"),
                    ("SQUIRREL", "A bushy-tailed animal that gathers nuts"),
                    ("FLAMINGO", "A pink wading bird with long thin legs")),
                CreateCurated("Animals", 8,
                    ("ALLIGATOR", "A broad-snouted reptile found in American swamps"),
                    ("PORCUPINE", "A rodent covered in sharp quills"),
                    ("JELLYFISH", "A soft sea creature with trailing tentacles")),
                CreateCurated("Animals", 9,
                    ("RHINOCEROS", "A huge horned herbivore with thick skin"),
                    ("SALAMANDER", "An amphibian often mistaken for a lizard"),
                    ("KINGFISHER", "A brightly coloured diving bird that catches fish")),
                CreateCurated("Animals", 10,
                    ("HIPPOPOTAMUS", "A massive river animal with a huge mouth"),
                    ("RATTLESNAKE", "A venomous snake with a noisy tail"),
                    ("PTERODACTYL", "A prehistoric flying reptile with leathery wings"))
            };

            var programming = new List<LevelDefinition>
            {
                CreateCurated("Programming", 1,
                    ("CODE", "Instructions written for a computer"),
                    ("LOOP", "A block that repeats"),
                    ("BYTE", "Eight bits of data")),
                CreateCurated("Programming", 2,
                    ("PYTHON", "A popular programming language named after a snake"),
                    ("STRING", "A sequence of text characters"),
                    ("METHOD", "A function that belongs to a class")),
                CreateCurated("Programming", 3,
                    ("ALGORITHM", "A step-by-step procedure for solving a problem"),
                    ("JAVASCRIPT", "The language of the web browser"),
                    ("COMPILER", "Translates source code into machine code")),
                CreateCurated("Programming", 4,
                    ("BINARY", "Number system made of only zeroes and ones"),
                    ("SERVER", "A computer that provides services to others"),
                    ("DEBUG", "Find and fix errors in code")),
                CreateCurated("Programming", 5,
                    ("FRAMEWORK", "A reusable structure for building software"),
                    ("RECURSION", "A function that calls itself"),
                    ("DEPLOYMENT", "Releasing software for others to use")),
                CreateCurated("Programming", 6,
                    ("VARIABLE", "A named container for a value"),
                    ("FUNCTION", "A reusable block of code that performs a task"),
                    ("DATABASE", "An organised collection of stored data")),
                CreateCurated("Programming", 7,
                    ("INTERFACE", "A shared contract that classes can implement"),
                    ("CONTAINER", "A lightweight package that holds an app and its dependencies"),
                    ("MIDDLEWARE", "Software that sits between a request and a response")),
                CreateCurated("Programming", 8,
                    ("INHERITANCE", "Letting one class build on another"),
                    ("SYNCHRONOUS", "Code that runs one step at a time, in order"),
                    ("DISTRIBUTED", "A system spread across multiple computers")),
                CreateCurated("Programming", 9,
                    ("POLYMORPHISM", "One interface taking on many forms"),
                    ("ASYNCHRONOUS", "Code that does not wait for a task to finish"),
                    ("OPTIMIZATION", "Making code faster or use fewer resources")),
                CreateCurated("Programming", 10,
                    ("SYNCHRONIZED", "Access protected so only one task uses it at a time"),
                    ("CONCURRENCY", "Handling several tasks during the same time period"),
                    ("REPOSITORY", "A central place where code or data is stored"))
            };

            var science = new List<LevelDefinition>
            {
                CreateCurated("Science", 1,
                    ("ATOM", "The smallest building block of matter"),
                    ("CELL", "The basic unit of life"),
                    ("GENE", "A unit of heredity")),
                CreateCurated("Science", 2,
                    ("PLANET", "A world that orbits a star"),
                    ("ENERGY", "The ability to do work"),
                    ("OXYGEN", "The element we breathe in")),
                CreateCurated("Science", 3,
                    ("GRAVITY", "The force that pulls things down"),
                    ("MOLECULE", "A group of atoms bonded together"),
                    ("EVOLUTION", "How species change over time")),
                CreateCurated("Science", 4,
                    ("CARBON", "An element found in all living things"),
                    ("MAGNET", "An object that attracts iron"),
                    ("FOSSIL", "Preserved remains of an ancient organism")),
                CreateCurated("Science", 5,
                    ("MICROSCOPE", "An instrument used to see tiny things"),
                    ("ELECTRON", "A negatively charged particle in an atom"),
                    ("CHEMISTRY", "The science of substances and reactions")),
                CreateCurated("Science", 6,
                    ("NEUTRON", "A particle in the nucleus with no charge"),
                    ("VOLCANO", "A mountain that can erupt with lava"),
                    ("ECLIPSE", "When one heavenly body hides another")),
                CreateCurated("Science", 7,
                    ("PRESSURE", "Force applied over an area"),
                    ("MAGNETIC", "Describes a field that attracts or repels"),
                    ("SPECTRUM", "A range of colours or wavelengths")),
                CreateCurated("Science", 8,
                    ("ORGANISM", "Any individual living thing"),
                    ("CHEMICAL", "A substance formed by a chemical process"),
                    ("HYPOTHESIS", "A testable explanation for an observation")),
                CreateCurated("Science", 9,
                    ("ATMOSPHERE", "The layer of gases surrounding a planet"),
                    ("TEMPERATURE", "A measure of how hot or cold something is"),
                    ("ACCELERATION", "The rate at which velocity changes")),
                CreateCurated("Science", 10,
                    ("BIODIVERSITY", "The variety of living species in an area"),
                    ("CONDENSATION", "The change of water vapour into liquid"),
                    ("BICARBONATE", "A compound that helps regulate blood acidity"))
            };

            var world = new List<LevelDefinition>
            {
                CreateCurated("World", 1,
                    ("PARIS", "The capital city of France"),
                    ("EGYPT", "The country of the pyramids"),
                    ("JAPAN", "The island nation of the rising sun")),
                CreateCurated("World", 2,
                    ("AMAZON", "The largest rainforest on Earth"),
                    ("SAHARA", "The largest hot desert in the world"),
                    ("EUROPE", "The continent with dozens of countries")),
                CreateCurated("World", 3,
                    ("EVEREST", "The tallest mountain above sea level"),
                    ("AUSTRALIA", "The country and continent down under"),
                    ("ATLANTIC", "The ocean between the Americas and Europe")),
                CreateCurated("World", 4,
                    ("CANADA", "A large country known for maple leaves"),
                    ("BRAZIL", "A South American country famous for carnival"),
                    ("MEXICO", "A country known for tacos and ancient ruins")),
                CreateCurated("World", 5,
                    ("GALAPAGOS", "An island chain famous for unique wildlife"),
                    ("MADAGASCAR", "A large island country off Africa's coast"),
                    ("ANTARCTICA", "The frozen continent at the bottom of the world")),
                CreateCurated("World", 6,
                    ("GERMANY", "A European country famous for castles and cars"),
                    ("MOROCCO", "A North African country with bustling souks"),
                    ("VIETNAM", "A Southeast Asian country with a long coastline")),
                CreateCurated("World", 7,
                    ("PORTUGAL", "A western European country known for explorers"),
                    ("SCOTLAND", "The northern part of the United Kingdom"),
                    ("THAILAND", "A Southeast Asian country once called Siam")),
                CreateCurated("World", 8,
                    ("ARGENTINA", "A South American country famous for tango"),
                    ("INDONESIA", "The world's largest archipelagic country"),
                    ("VENEZUELA", "A South American country on the Caribbean coast")),
                CreateCurated("World", 9,
                    ("NETHERLANDS", "A low-lying European country famous for canals"),
                    ("PHILIPPINES", "A Southeast Asian nation of over 7,000 islands"),
                    ("ARCHIPELAGO", "A group or chain of islands")),
                CreateCurated("World", 10,
                    ("KILIMANJARO", "The highest mountain in Africa"),
                    ("MESOPOTAMIA", "The ancient land between the Tigris and Euphrates"),
                    ("YELLOWSTONE", "A famous national park with geysers and bison"))
            };

            var everyday = new List<LevelDefinition>
            {
                CreateCurated("Everyday", 1,
                    ("BOOK", "Pages bound together for reading"),
                    ("RAIN", "Water falling from the clouds"),
                    ("MUSIC", "Organised sounds and rhythm")),
                CreateCurated("Everyday", 2,
                    ("KITCHEN", "The room where meals are cooked"),
                    ("HOLIDAY", "A time for rest and travel"),
                    ("LIBRARY", "A quiet place full of books")),
                CreateCurated("Everyday", 3,
                    ("ADVENTURE", "An exciting and unusual experience"),
                    ("HAPPINESS", "The feeling of being joyful"),
                    ("CHOCOLATE", "A sweet treat made from cocoa")),
                CreateCurated("Everyday", 4,
                    ("GARDEN", "A place where plants and flowers grow"),
                    ("WINDOW", "A glass opening in a wall to see outside"),
                    ("PENCIL", "A writing tool that can be erased")),
                CreateCurated("Everyday", 5,
                    ("BREAKFAST", "The first meal of the day"),
                    ("VACATION", "A break from work or school"),
                    ("WEEKEND", "Saturday and Sunday together")),
                CreateCurated("Everyday", 6,
                    ("JOURNEY", "A trip from one place to another"),
                    ("LANTERN", "A portable light inside a protective case"),
                    ("CUSHION", "A soft pad for sitting or resting on")),
                CreateCurated("Everyday", 7,
                    ("UMBRELLA", "You open it when rain starts falling"),
                    ("SANDWICH", "Two slices of bread with filling between"),
                    ("NOTEBOOK", "A book of blank pages for writing notes")),
                CreateCurated("Everyday", 8,
                    ("TELEPHONE", "A device used to call someone far away"),
                    ("FURNITURE", "Tables, chairs, and other household items"),
                    ("VEGETABLE", "A plant food such as carrot or broccoli")),
                CreateCurated("Everyday", 9,
                    ("TOOTHBRUSH", "You use it with toothpaste every morning"),
                    ("EXPERIENCE", "Knowledge or skill gained by doing something"),
                    ("RESTAURANT", "A place where meals are ordered and served")),
                CreateCurated("Everyday", 10,
                    ("CELEBRATION", "A happy event marked with festivities"),
                    ("IMAGINATION", "The ability to create ideas in your mind"),
                    ("COOPERATION", "Working together towards a shared goal"))
            };

            return new Dictionary<string, IReadOnlyList<LevelDefinition>>
            {
                ["Animals"] = animals,
                ["Programming"] = programming,
                ["Science"] = science,
                ["World"] = world,
                ["Everyday"] = everyday
            };
        }

        private static Dictionary<string, IReadOnlyList<WordEntry>> BuildExtraPools()
        {
            var extraByCategory = new Dictionary<string, (string Word, string Hint)[]>
            {
                ["Animals"] = new[]
                {
                    ("LION", "A roaring big cat that lives in prides"),
                    ("BEAR", "A large furry animal that loves honey"),
                    ("WOLF", "A wild canine that hunts in packs"),
                    ("DEER", "A graceful forest animal that grows antlers"),
                    ("HORSE", "A powerful animal people ride"),
                    ("WHALE", "The largest animal in the ocean"),
                    ("SHARK", "A feared ocean predator with sharp teeth"),
                    ("OCTOPUS", "A sea animal with eight arms"),
                    ("TURTLE", "A reptile that carries its home on its back"),
                    ("SNAKE", "A legless reptile that slithers"),
                    ("EAGLE", "A large bird with sharp eyesight"),
                    ("OWL", "A nocturnal bird known for hooting"),
                    ("FROG", "An amphibian that jumps and croaks"),
                    ("GIRAFFE", "The tallest animal, with a long neck"),
                    ("CHEETAH", "The fastest land animal"),
                    ("GORILLA", "The largest living primate"),
                    ("BUFFALO", "A large horned grazing animal"),
                    ("GAZELLE", "A slender antelope known for speed"),
                    ("PELICAN", "A water bird with a large throat pouch"),
                    ("TOUCAN", "A tropical bird with a huge colourful bill"),
                    ("WALRUS", "A tusked marine mammal of the Arctic"),
                    ("MEERKAT", "A small burrowing mammal that stands on guard"),
                    ("HEDGEHOG", "A small spiny animal that rolls into a ball"),
                    ("RACCOON", "A masked nocturnal animal with a ringed tail"),
                    ("KOALA", "A sleepy Australian animal that eats eucalyptus"),
                    ("BADGER", "A burrowing mammal with bold facial stripes"),
                    ("OTTER", "A playful river mammal that swims on its back"),
                    ("FALCON", "A fast bird of prey used in hunting"),
                    ("PEACOCK", "A bird famous for its colourful tail display"),
                    ("LOBSTER", "A clawed crustacean that turns red when cooked"),
                    ("SEAHORSE", "A small fish with a horse-like head and curled tail"),
                    ("WOLVERINE", "A stocky, powerful member of the weasel family"),
                    ("CHINCHILLA", "A soft-furred rodent from the Andes"),
                    ("ARMADILLO", "A mammal protected by bony plates"),
                    ("COCKATOO", "A crested parrot with a loud call"),
                    ("DROMEDARY", "A single-humped desert camel"),
                    ("OSTRICH", "The largest living bird, which cannot fly"),
                    ("PLATYPUS", "An egg-laying mammal with a duck-like bill"),
                    ("TARANTULA", "A large hairy spider"),
                    ("ANACONDA", "A giant constrictor snake of South America"),
                    ("MANDRILL", "A colourful-faced African primate"),
                    ("WOODPECKER", "A bird that drills into tree trunks"),
                    ("HUMMINGBIRD", "A tiny bird that hovers and beats its wings rapidly"),
                    ("CUTTLEFISH", "A sea creature related to squid with changing skin"),
                    ("WILDEBEEST", "A large African antelope also called a gnu")
                },
                ["Programming"] = new[]
                {
                    ("ARRAY", "An ordered list of items accessed by index"),
                    ("CLASS", "A blueprint for creating objects"),
                    ("CACHE", "Fast temporary storage for frequently used data"),
                    ("STACK", "A last-in, first-out data structure"),
                    ("QUEUE", "A first-in, first-out data structure"),
                    ("PIXEL", "The smallest dot in a digital image"),
                    ("BUG", "An error that makes software misbehave"),
                    ("KERNEL", "The core part of an operating system"),
                    ("SOCKET", "An endpoint for network communication"),
                    ("THREAD", "A single path of execution within a process"),
                    ("MODULE", "A self-contained unit of software"),
                    ("OBJECT", "An instance of a class with data and behaviour"),
                    ("MEMORY", "Where a program stores data while running"),
                    ("BRANCH", "A separate line of development in version control"),
                    ("MERGE", "Combine changes from different branches"),
                    ("COMMIT", "A saved snapshot of code changes"),
                    ("LINUX", "An open-source operating system kernel"),
                    ("RUST", "A systems programming language focused on safety"),
                    ("KOTLIN", "A modern JVM language popular for Android"),
                    ("SWIFT", "Apple's language for iOS and macOS apps"),
                    ("TYPESCRIPT", "A typed superset of JavaScript"),
                    ("MARKDOWN", "A lightweight syntax for formatting text"),
                    ("TERMINAL", "A text interface for running commands"),
                    ("COMPONENT", "A reusable building block of a user interface"),
                    ("ENDPOINT", "A specific URL where an API can be accessed"),
                    ("PROTOCOL", "A set of rules for communicating over a network"),
                    ("ENCRYPTION", "Encoding data so only authorized parties can read it"),
                    ("REFACTORING", "Improving code structure without changing behaviour"),
                    ("ITERATION", "One pass through a repeating process"),
                    ("BOOLEAN", "A type with only true and false values"),
                    ("REGISTER", "A small, fast storage location inside a CPU"),
                    ("RUNTIME", "The environment where a program executes"),
                    ("PACKAGE", "A bundled unit of installable software"),
                    ("VERSION", "A numbered state of a piece of software"),
                    ("GATEWAY", "An entry point that routes traffic between networks"),
                    ("MIGRATION", "A planned change to move or transform data"),
                    ("PARAMETER", "An input passed into a function"),
                    ("CONDITION", "An expression that controls which code runs"),
                    ("NETWORK", "A group of connected computers"),
                    ("PASSWORD", "A secret string used to prove identity"),
                    ("PARSER", "A component that analyses source code structure"),
                    ("GARBAGE", "Data or objects no longer needed in memory")
                },
                ["Science"] = new[]
                {
                    ("LIGHT", "Visible radiation that lets us see"),
                    ("SOUND", "Vibrations that travel through a medium"),
                    ("MASS", "The amount of matter in an object"),
                    ("FORCE", "A push or pull on an object"),
                    ("ACID", "A substance with a low pH"),
                    ("BASE", "A substance that neutralizes an acid"),
                    ("PROTON", "A positively charged particle in the nucleus"),
                    ("NUCLEUS", "The central core of an atom"),
                    ("ENZYME", "A protein that speeds up chemical reactions"),
                    ("MITOSIS", "Cell division that produces identical cells"),
                    ("VIRUS", "A tiny infectious agent that needs a host cell"),
                    ("BACTERIA", "Single-celled organisms found almost everywhere"),
                    ("ECOSYSTEM", "A community of living things and their environment"),
                    ("HABITAT", "The natural home of a plant or animal"),
                    ("CHLOROPHYLL", "The green pigment plants use to capture light"),
                    ("VELOCITY", "Speed in a given direction"),
                    ("FRICTION", "A force that resists motion between surfaces"),
                    ("INERTIA", "The tendency of an object to resist change in motion"),
                    ("CIRCUIT", "A closed path that electricity can flow through"),
                    ("CURRENT", "The flow of electric charge"),
                    ("VOLTAGE", "The electrical potential difference between two points"),
                    ("WAVELENGTH", "The distance between two consecutive wave peaks"),
                    ("FREQUENCY", "The number of wave cycles per second"),
                    ("COMET", "An icy body that develops a glowing tail near the Sun"),
                    ("METEOR", "A space rock that burns up in the atmosphere"),
                    ("GALAXY", "A vast system of stars, gas, and dust"),
                    ("NEBULA", "A cloud of gas and dust in space"),
                    ("SATURN", "The ringed gas giant"),
                    ("JUPITER", "The largest planet in the solar system"),
                    ("MERCURY", "The smallest planet, closest to the Sun"),
                    ("VENUS", "The hottest planet in the solar system"),
                    ("NEPTUNE", "The farthest planet from the Sun"),
                    ("ASTEROID", "A rocky object orbiting the Sun"),
                    ("UNIVERSE", "All of space and everything in it"),
                    ("QUANTUM", "Relating to the smallest units of energy and matter"),
                    ("ISOTOPE", "Variants of an element with different neutron counts"),
                    ("CATALYST", "A substance that speeds up a reaction without being consumed"),
                    ("SOLUTION", "A homogeneous mixture of solute and solvent"),
                    ("COMPOUND", "A substance made of two or more elements"),
                    ("REACTION", "A process in which substances change into new ones"),
                    ("OBSERVATION", "Information gathered using the senses or instruments"),
                    ("EXPERIMENT", "A controlled test used to investigate a hypothesis"),
                    ("ADAPTATION", "A trait that helps an organism survive"),
                    ("EXTINCTION", "The complete disappearance of a species"),
                    ("CHROMOSOME", "A threadlike structure carrying genetic information"),
                    ("MEMBRANE", "A thin barrier surrounding a cell or organelle"),
                    ("CYTOPLASM", "The jelly-like substance inside a cell"),
                    ("CHLOROPLAST", "The organelle where photosynthesis takes place"),
                    ("GEOTHERMAL", "Relating to heat from inside the Earth"),
                    ("SEISMIC", "Relating to earthquakes"),
                    ("MOMENTUM", "The product of an object's mass and velocity")
                },
                ["World"] = new[]
                {
                    ("ITALY", "The boot-shaped Mediterranean country"),
                    ("SPAIN", "A European country famous for tapas and flamenco"),
                    ("GREECE", "The birthplace of the Olympic Games"),
                    ("INDIA", "A South Asian country famous for the Taj Mahal"),
                    ("CHINA", "The country of the Great Wall"),
                    ("KENYA", "An East African country famous for safaris"),
                    ("PERU", "A South American country home to Machu Picchu"),
                    ("CHILE", "A long, narrow country along South America's west coast"),
                    ("CUBA", "A Caribbean island nation famous for cigars and music"),
                    ("ICELAND", "A Nordic island country of volcanoes and glaciers"),
                    ("NORWAY", "A Scandinavian country known for fjords"),
                    ("SWEDEN", "A Scandinavian country famous for design and music"),
                    ("FINLAND", "The land of a thousand lakes"),
                    ("POLAND", "A Central European country whose capital is Warsaw"),
                    ("TURKEY", "A transcontinental country bridging Europe and Asia"),
                    ("JORDAN", "An Arab country famous for the ancient city of Petra"),
                    ("NIGERIA", "Africa's most populous country"),
                    ("ETHIOPIA", "A Horn of Africa country known for its ancient history"),
                    ("TANZANIA", "An East African country home to Mount Kilimanjaro"),
                    ("ZIMBABWE", "A southern African country famous for Victoria Falls"),
                    ("BOTSWANA", "A southern African country known for wildlife reserves"),
                    ("NAMIBIA", "A southwestern African country famous for its desert dunes"),
                    ("IRELAND", "The Emerald Isle"),
                    ("BELGIUM", "A European country famous for waffles and chocolate"),
                    ("DENMARK", "The Scandinavian country of LEGO and hygge"),
                    ("UKRAINE", "A large Eastern European country known for its wheat fields"),
                    ("RUSSIA", "The largest country in the world by area"),
                    ("KAZAKHSTAN", "A large landlocked country in Central Asia"),
                    ("PAKISTAN", "A South Asian country whose capital is Islamabad"),
                    ("MALAYSIA", "A Southeast Asian country split across two regions"),
                    ("SINGAPORE", "A small island city-state at the tip of the Malay Peninsula"),
                    ("CAMBODIA", "A Southeast Asian country home to Angkor Wat"),
                    ("MYANMAR", "A Southeast Asian country formerly called Burma"),
                    ("MONGOLIA", "A landlocked country between Russia and China"),
                    ("PANAMA", "The Central American country with a famous canal"),
                    ("COLOMBIA", "A South American country famous for coffee"),
                    ("BOLIVIA", "A landlocked South American country with high-altitude salt flats"),
                    ("ECUADOR", "A South American country named after the equator"),
                    ("URUGUAY", "A small South American country between Argentina and Brazil"),
                    ("PARAGUAY", "A landlocked South American country"),
                    ("NILE", "The longest river in Africa"),
                    ("DANUBE", "A major river flowing through central Europe"),
                    ("HIMALAYAS", "The mountain range containing Mount Everest"),
                    ("ANDES", "The longest continental mountain range in the world"),
                    ("ALPS", "The famous mountain range in Europe"),
                    ("PACIFIC", "The largest and deepest ocean"),
                    ("ARCTIC", "The icy ocean around the North Pole"),
                    ("GOBI", "A vast desert in Asia"),
                    ("TUNDRA", "A cold, treeless biome of the far north"),
                    ("EQUATOR", "The imaginary line around the middle of the Earth"),
                    ("CONTINENT", "A large continuous landmass, such as Africa"),
                    ("PENINSULA", "A piece of land almost surrounded by water"),
                    ("SAVANNA", "A grassy tropical plain with scattered trees"),
                    ("PLATEAU", "An area of raised flat land")
                },
                ["Everyday"] = new[]
                {
                    ("CHAIR", "A piece of furniture made for sitting"),
                    ("TABLE", "A flat surface supported by legs"),
                    ("DOOR", "You open it to enter a room"),
                    ("LAMP", "A device that gives light"),
                    ("CLOCK", "A device that shows the time"),
                    ("SPOON", "A utensil used for eating soup or cereal"),
                    ("FORK", "A utensil with prongs for picking up food"),
                    ("PLATE", "A flat dish for serving food"),
                    ("TOWEL", "Cloth used for drying after a wash"),
                    ("SOAP", "You use it with water to clean your hands"),
                    ("BRUSH", "A tool with bristles for cleaning or styling"),
                    ("MIRROR", "A glass surface that shows your reflection"),
                    ("PILLOW", "A soft support for your head in bed"),
                    ("BLANKET", "A warm cover for sleeping"),
                    ("CARPET", "A thick woven covering for a floor"),
                    ("CURTAIN", "Cloth hung over a window for privacy"),
                    ("GARAGE", "A building where a car is parked"),
                    ("BALCONY", "A platform projecting from the outside of a building"),
                    ("ELEVATOR", "A lift that carries people between floors"),
                    ("STAIRCASE", "A set of steps connecting different floors"),
                    ("BACKPACK", "A bag carried on your back"),
                    ("WALLET", "A small folding case for cards and cash"),
                    ("KEYRING", "A ring that holds keys together"),
                    ("SCISSORS", "A cutting tool with two pivoting blades"),
                    ("BANDAGE", "A strip of cloth used to cover a wound"),
                    ("MEDICINE", "A substance taken to treat illness"),
                    ("RECIPE", "Instructions for preparing a dish"),
                    ("GROCERY", "A store that sells food and household goods"),
                    ("MARKET", "A place where people buy and sell goods"),
                    ("BAKERY", "A shop that sells bread and cakes"),
                    ("LAUNDRY", "Clothes and linens that need washing"),
                    ("BIRTHDAY", "The yearly celebration of the day you were born"),
                    ("ANNIVERSARY", "A yearly date marking a special event"),
                    ("GRADUATION", "The ceremony for finishing a course of study"),
                    ("INTERVIEW", "A formal meeting where someone is questioned for a job"),
                    ("SCHEDULE", "A plan showing when things will happen"),
                    ("CALENDAR", "A chart showing the days and months of the year"),
                    ("ENVELOPE", "A paper cover for sending a letter"),
                    ("NEWSPAPER", "A printed publication with daily news"),
                    ("MAGAZINE", "A periodical publication with articles and pictures"),
                    ("TELEVISION", "A device for watching broadcast programmes"),
                    ("COMPUTER", "An electronic machine that processes data"),
                    ("KEYBOARD", "A device with keys for typing"),
                    ("HEADPHONES", "A pair of speakers worn over the ears"),
                    ("LUGGAGE", "Bags and cases carried by a traveller"),
                    ("PASSPORT", "An official document used for international travel"),
                    ("AIRPORT", "A place where aircraft take off and land"),
                    ("RAILWAY", "A track system for trains"),
                    ("BICYCLE", "A two-wheeled vehicle powered by pedalling"),
                    ("HELMET", "A hard hat that protects your head"),
                    ("SNEAKER", "A soft shoe worn for sports or casual wear"),
                    ("SWEATER", "A knitted garment worn on the upper body"),
                    ("JACKET", "A short coat worn outdoors"),
                    ("POCKET", "A small pouch sewn into clothing"),
                    ("BUTTON", "A small fastener used on clothes"),
                    ("ZIPPER", "A fastener with interlocking teeth"),
                    ("APRON", "A protective garment worn while cooking"),
                    ("KETTLE", "A container used to boil water"),
                    ("SKILLET", "A heavy frying pan"),
                    ("BLENDER", "An appliance that purées food and drinks"),
                    ("TOASTER", "An appliance that browns slices of bread"),
                    ("CANDLE", "A wax stick with a wick that gives light"),
                    ("BATTERY", "A device that stores and supplies electrical power"),
                    ("BALLOON", "An inflatable bag often filled with helium"),
                    ("PRESENT", "A gift given to someone on a special occasion"),
                    ("PICNIC", "An outdoor meal eaten on a blanket"),
                    ("BARBECUE", "A meal cooked outdoors over a fire or grill"),
                    ("CAMPFIRE", "An outdoor fire used for warmth and cooking"),
                    ("HAMMOCK", "A hanging bed made of rope or cloth"),
                    ("TENT", "A portable shelter made of fabric"),
                    ("COMPASS", "A tool that shows direction using a magnetic needle"),
                    ("WARDROBE", "A tall cupboard for hanging clothes")
                }
            };

            var pools = new Dictionary<string, IReadOnlyList<WordEntry>>();
            foreach (string category in Categories)
            {
                var pool = new List<WordEntry>();
                var seen = new HashSet<string>(StringComparer.Ordinal);

                foreach ((string word, string hint) in extraByCategory[category])
                {
                    string upper = word.ToUpperInvariant();
                    if (seen.Add(upper))
                    {
                        pool.Add(new WordEntry(upper, hint));
                    }
                }

                pools[category] = pool;
            }

            return pools;
        }

        private static Dictionary<string, IReadOnlyList<WordEntry>> BuildPools()
        {
            var pools = new Dictionary<string, IReadOnlyList<WordEntry>>();
            foreach (string category in Categories)
            {
                var pool = new List<WordEntry>();
                var seen = new HashSet<string>(StringComparer.Ordinal);

                foreach (LevelDefinition level in CuratedLevels[category])
                {
                    foreach (WordEntry word in level.Words)
                    {
                        if (seen.Add(word.Word))
                        {
                            pool.Add(word);
                        }
                    }
                }

                foreach (WordEntry word in ExtraPools[category])
                {
                    if (seen.Add(word.Word))
                    {
                        pool.Add(word);
                    }
                }

                pools[category] = pool;
            }

            return pools;
        }

        private static LevelDefinition CreateCurated(
            string category,
            int localNumber,
            params (string Word, string Hint)[] entries)
        {
            var words = new List<WordEntry>(entries.Length);
            foreach ((string word, string hint) in entries)
            {
                words.Add(new WordEntry(word.ToUpperInvariant(), hint));
            }

            return new LevelDefinition(
                category,
                localNumber,
                LivesForLevel(localNumber),
                HintsForLevel(localNumber),
                words);
        }
    }
}
