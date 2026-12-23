import type { AttributeDefinition, CategoryNode } from '@/lib/api/masterDataTypes';

export interface FlatCategory extends CategoryNode {
    depth: number; // 0 = top level
    path: string[]; // the ids from the top level down to this category, itself included
}

// The tree as a list, every category directly followed by the ones below it
export function flatten(nodes: CategoryNode[], parentPath: string[] = []): FlatCategory[] {
    return nodes.flatMap((node) => {
        const path = [...parentPath, node.id];

        return [{ ...node, depth: parentPath.length, path }, ...flatten(node.children, path)];
    });
}

// The attributes an item of this category has. An attribute without categories belongs to every item,
// and an attribute of a category also belongs to the categories below it.
export function attributesFor(
    definitions: AttributeDefinition[],
    categories: FlatCategory[],
    categoryId: string | null,
): AttributeDefinition[] {
    const path = categories.find((category) => category.id === categoryId)?.path ?? [];

    return definitions.filter(
        (definition) =>
            definition.status === 'Active' &&
            (definition.applicableCategoryIds.length === 0 ||
                definition.applicableCategoryIds.some((id) => path.includes(id))),
    );
}
