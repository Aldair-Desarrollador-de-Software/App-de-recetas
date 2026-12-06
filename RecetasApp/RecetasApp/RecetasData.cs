using System.Collections.Generic;
using System.Drawing;

namespace RecetasApp
{
    public static class RecetasData
    {
        private static readonly Color Desayuno = Color.FromArgb(255, 167, 38);
        private static readonly Color Rapido = Color.FromArgb(255, 112, 67);
        private static readonly Color Mexicana = Color.FromArgb(239, 83, 80);
        private static readonly Color Ensalada = Color.FromArgb(102, 187, 106);
        private static readonly Color Sopa = Color.FromArgb(38, 166, 154);
        private static readonly Color Pasta = Color.FromArgb(171, 71, 188);
        private static readonly Color Fuerte = Color.FromArgb(92, 107, 192);

        public static List<Receta> Obtener()
        {
            List<Receta> l = new List<Receta>();

            l.Add(new Receta("Sándwich de jamón y queso", "Rápido", "10 min", 2, Rapido,
                new string[] {
                    "4 rebanadas de pan de caja",
                    "4 rebanadas de jamón",
                    "2 rebanadas de queso amarillo o manchego",
                    "1 jitomate en rodajas",
                    "Hojas de lechuga",
                    "Mayonesa y mostaza al gusto",
                    "1 cucharada de mantequilla"
                },
                new string[] {
                    "Unta mayonesa y mostaza en el interior de las rebanadas de pan.",
                    "Acomoda la lechuga, el jitomate, el jamón y el queso sobre dos de las rebanadas.",
                    "Cubre con las otras rebanadas y presiona suavemente.",
                    "Derrite la mantequilla en un sartén y dora el sándwich 2 minutos por lado hasta que el queso se derrita.",
                    "Corta en diagonal y sirve caliente."
                }));

            l.Add(new Receta("Hot cakes esponjosos", "Desayuno", "20 min", 4, Desayuno,
                new string[] {
                    "1 1/2 tazas de harina",
                    "2 cucharadas de azúcar",
                    "2 cucharaditas de polvo para hornear",
                    "1 pizca de sal",
                    "1 taza de leche",
                    "1 huevo",
                    "2 cucharadas de mantequilla derretida",
                    "Miel o fruta para servir"
                },
                new string[] {
                    "Mezcla en un tazón la harina, el azúcar, el polvo para hornear y la sal.",
                    "En otro recipiente bate la leche, el huevo y la mantequilla derretida.",
                    "Une ambas mezclas sin batir de más; no importa que queden algunos grumos.",
                    "Calienta un sartén antiadherente a fuego medio y vierte un cucharón de masa.",
                    "Cuando aparezcan burbujas en la superficie, voltea y cocina 1 minuto más.",
                    "Sirve en torre con miel y fruta."
                }));

            l.Add(new Receta("Huevos rancheros", "Desayuno", "25 min", 2, Desayuno,
                new string[] {
                    "4 huevos",
                    "4 tortillas de maíz",
                    "3 jitomates",
                    "1/4 de cebolla",
                    "1 chile serrano",
                    "1 diente de ajo",
                    "Aceite y sal al gusto"
                },
                new string[] {
                    "Licúa los jitomates con la cebolla, el chile y el ajo.",
                    "Fríe la salsa en un poco de aceite 8 minutos y sazona con sal.",
                    "Fríe los huevos al gusto en otro sartén.",
                    "Calienta ligeramente las tortillas en aceite.",
                    "Coloca dos tortillas por plato, encima los huevos y baña con la salsa caliente."
                }));

            l.Add(new Receta("Guacamole clásico", "Botana", "10 min", 4, Ensalada,
                new string[] {
                    "3 aguacates maduros",
                    "1/4 de cebolla picada finamente",
                    "1 jitomate sin semillas picado",
                    "1 chile serrano picado",
                    "Cilantro fresco picado",
                    "Jugo de 1 limón",
                    "Sal al gusto"
                },
                new string[] {
                    "Machaca los aguacates con un tenedor dejando algunos trozos.",
                    "Agrega la cebolla, el jitomate, el chile y el cilantro.",
                    "Añade el jugo de limón y la sal; mezcla con cuidado.",
                    "Sirve de inmediato con totopos."
                }));

            l.Add(new Receta("Tacos de pollo", "Mexicana", "35 min", 4, Mexicana,
                new string[] {
                    "2 pechugas de pollo cocidas y deshebradas",
                    "12 tortillas de maíz",
                    "1/2 cebolla picada",
                    "2 jitomates picados",
                    "1 diente de ajo",
                    "Aceite, sal y pimienta",
                    "Lechuga, crema y queso fresco para decorar"
                },
                new string[] {
                    "Sofríe la cebolla y el ajo en un poco de aceite hasta que estén transparentes.",
                    "Agrega el jitomate y cocina 5 minutos.",
                    "Incorpora el pollo deshebrado, sazona con sal y pimienta y cocina 5 minutos más.",
                    "Calienta las tortillas, rellénalas con el pollo y enróllalas.",
                    "Fríe los tacos hasta que estén dorados y crujientes.",
                    "Sirve con lechuga, crema y queso fresco."
                }));

            l.Add(new Receta("Quesadillas de queso", "Rápido", "10 min", 2, Rapido,
                new string[] {
                    "4 tortillas de harina o maíz",
                    "200 g de queso Oaxaca o mozzarella",
                    "1 cucharadita de aceite",
                    "Salsa al gusto"
                },
                new string[] {
                    "Calienta un comal o sartén a fuego medio con una gota de aceite.",
                    "Coloca la tortilla, agrega el queso deshebrado en una mitad y dobla.",
                    "Cocina 2 minutos por lado hasta que el queso se derrita y la tortilla esté dorada.",
                    "Sirve con salsa."
                }));

            l.Add(new Receta("Espagueti con salsa de tomate", "Pasta", "30 min", 4, Pasta,
                new string[] {
                    "400 g de espagueti",
                    "6 jitomates maduros",
                    "2 dientes de ajo",
                    "1/4 de cebolla",
                    "3 cucharadas de aceite de oliva",
                    "Albahaca fresca",
                    "Sal, pimienta y queso parmesano"
                },
                new string[] {
                    "Cuece el espagueti en agua con sal según las instrucciones del paquete.",
                    "Licúa los jitomates con la cebolla y el ajo.",
                    "Calienta el aceite de oliva y vierte la salsa; cocina 15 minutos a fuego bajo.",
                    "Sazona con sal y pimienta y añade la albahaca.",
                    "Mezcla la pasta escurrida con la salsa y sirve con parmesano."
                }));

            l.Add(new Receta("Ensalada César con pollo", "Ensalada", "20 min", 2, Ensalada,
                new string[] {
                    "1 lechuga romana",
                    "1 pechuga de pollo",
                    "1 taza de crutones",
                    "Queso parmesano rallado",
                    "1/2 taza de aderezo César",
                    "Sal, pimienta y un poco de aceite"
                },
                new string[] {
                    "Sazona la pechuga con sal y pimienta y dórala en un sartén con aceite 6 minutos por lado.",
                    "Deja reposar el pollo y córtalo en tiras.",
                    "Lava y trocea la lechuga; colócala en un tazón grande.",
                    "Agrega el aderezo y mezcla bien.",
                    "Sirve con el pollo, los crutones y abundante parmesano."
                }));

            l.Add(new Receta("Sopa de verduras", "Sopa", "40 min", 4, Sopa,
                new string[] {
                    "2 zanahorias en cubos",
                    "2 calabacitas en cubos",
                    "1 papa en cubos",
                    "1 elote desgranado",
                    "1/4 de cebolla",
                    "1 diente de ajo",
                    "1 litro de caldo de verduras o pollo",
                    "Sal, pimienta y cilantro"
                },
                new string[] {
                    "Sofríe la cebolla y el ajo en una olla con un poco de aceite.",
                    "Agrega la zanahoria, la papa y el elote; cocina 3 minutos.",
                    "Vierte el caldo y deja hervir 15 minutos.",
                    "Añade las calabacitas y cocina 10 minutos más.",
                    "Sazona con sal y pimienta y sirve con cilantro picado."
                }));

            l.Add(new Receta("Arroz con pollo", "Plato fuerte", "50 min", 4, Fuerte,
                new string[] {
                    "2 tazas de arroz",
                    "4 piezas de pollo",
                    "1 jitomate",
                    "1/4 de cebolla",
                    "1 zanahoria en cubos",
                    "1/2 taza de chícharos",
                    "4 tazas de caldo de pollo",
                    "Aceite y sal"
                },
                new string[] {
                    "Dora las piezas de pollo en una cacerola con aceite y reserva.",
                    "En el mismo aceite fríe el arroz hasta que tome un color dorado.",
                    "Licúa el jitomate con la cebolla y agrégalo al arroz; cocina 3 minutos.",
                    "Añade el caldo caliente, la zanahoria, los chícharos y el pollo.",
                    "Tapa y cocina a fuego bajo 25 minutos sin destapar.",
                    "Deja reposar 5 minutos y esponja con un tenedor."
                }));

            l.Add(new Receta("Pizza casera", "Plato fuerte", "60 min", 4, Fuerte,
                new string[] {
                    "2 tazas de harina",
                    "1 sobre de levadura seca",
                    "3/4 de taza de agua tibia",
                    "2 cucharadas de aceite de oliva",
                    "1/2 taza de salsa de tomate",
                    "200 g de queso mozzarella",
                    "Pepperoni, champiñones o los ingredientes que prefieras"
                },
                new string[] {
                    "Mezcla la harina, la levadura, el agua, el aceite y una pizca de sal.",
                    "Amasa 8 minutos y deja reposar tapada 30 minutos.",
                    "Precalienta el horno a 220 °C.",
                    "Estira la masa en una charola, unta la salsa y cubre con el queso y los ingredientes.",
                    "Hornea 15 a 18 minutos hasta que el queso burbujee y se dore."
                }));

            l.Add(new Receta("Chilaquiles verdes", "Desayuno", "25 min", 3, Desayuno,
                new string[] {
                    "200 g de totopos",
                    "6 tomates verdes",
                    "2 chiles serranos",
                    "1/4 de cebolla",
                    "Cilantro",
                    "Crema, queso fresco y cebolla para decorar",
                    "Pollo deshebrado (opcional)"
                },
                new string[] {
                    "Hierve los tomates y los chiles 8 minutos.",
                    "Licúa con la cebolla, el cilantro y sal al gusto.",
                    "Calienta la salsa en un sartén hasta que hierva.",
                    "Agrega los totopos y mezcla 1 minuto para que no se ablanden de más.",
                    "Sirve de inmediato con crema, queso, cebolla y pollo."
                }));

            return l;
        }
    }
}
